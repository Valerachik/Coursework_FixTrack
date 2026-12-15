using FixTrack.Web.Models;
using FixTrack.Web.Repositories;
using FixTrack.Web.ViewModels;

namespace FixTrack.Web.Services;

public interface IRepairOrderService
{
    Task<RepairOrder> CreateCustomerOrderAsync(CustomerOrderCreateViewModel model);
    Task<RepairOrder> AssignTechnicianAsync(int orderId, int technicianId);
    Task<RepairOrder> ChangeStatusAsync(int orderId, RepairOrderStatus nextStatus, string? notes = null);
    Task<RepairOrder> AttachSparePartAsync(int orderId, int sparePartId, int quantity);
    Task<RepairOrder> UpdateLaborCostAsync(int orderId, decimal laborCost);
    Task<RepairOrder?> TrackByCodeAsync(string trackingCode);
    Task<int> GetCustomerCompletedCountAsync(int customerId);
}

public class RepairOrderService : IRepairOrderService
{
    private readonly IRepairOrderRepository _orderRepository;
    private readonly ICustomerRepository _customerRepository;
    private readonly IDeviceRepository _deviceRepository;
    private readonly IStatusTransitionService _statusService;
    private readonly ITechnicianService _technicianService;
    private readonly IInventoryService _inventoryService;
    private readonly IPricingService _pricingService;
    private readonly IWarrantyService _warrantyService;
    private readonly IDateTimeProvider _dateTimeProvider;

    public RepairOrderService(
        IRepairOrderRepository orderRepository,
        ICustomerRepository customerRepository,
        IDeviceRepository deviceRepository,
        IStatusTransitionService statusService,
        ITechnicianService technicianService,
        IInventoryService inventoryService,
        IPricingService pricingService,
        IWarrantyService warrantyService,
        IDateTimeProvider dateTimeProvider)
    {
        _orderRepository = orderRepository;
        _customerRepository = customerRepository;
        _deviceRepository = deviceRepository;
        _statusService = statusService;
        _technicianService = technicianService;
        _inventoryService = inventoryService;
        _pricingService = pricingService;
        _warrantyService = warrantyService;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<RepairOrder> CreateCustomerOrderAsync(CustomerOrderCreateViewModel model)
    {
        if (model.IsWarrantyClaim)
        {
            var warrantyCheck = await _warrantyService.CheckWarrantyByCodeAsync(
                model.PreviousOrderCode ?? string.Empty,
                model.SerialNumber);

            if (!warrantyCheck.IsEligible)
            {
                throw new InvalidOperationException(warrantyCheck.Message);
            }
        }

        var customer = await _customerRepository.GetByPhoneAsync(model.Phone);
        if (customer is null)
        {
            customer = new Customer
            {
                FullName = model.FullName.Trim(),
                Phone = model.Phone.Trim(),
                Email = string.IsNullOrWhiteSpace(model.Email) ? null : model.Email.Trim(),
                CreatedAt = _dateTimeProvider.UtcNow
            };
            await _customerRepository.AddAsync(customer);
            await _customerRepository.SaveChangesAsync();
        }

        var device = await _deviceRepository.GetBySerialAndCustomerAsync(model.SerialNumber, customer.Id);
        if (device is null)
        {
            device = new Device
            {
                CustomerId = customer.Id,
                Category = model.DeviceCategory.Trim(),
                Brand = model.DeviceBrand.Trim(),
                Model = model.DeviceModel.Trim(),
                SerialNumber = model.SerialNumber.Trim().ToUpperInvariant()
            };
            await _deviceRepository.AddAsync(device);
            await _deviceRepository.SaveChangesAsync();
        }

        var seq = await _orderRepository.GetNextSequenceNumberAsync();
        var year = _dateTimeProvider.UtcNow.Year;
        var trackingCode = $"FX-{year}-{seq:D4}";

        var order = new RepairOrder
        {
            TrackingCode = trackingCode,
            CustomerId = customer.Id,
            DeviceId = device.Id,
            ProblemDescription = model.ProblemDescription.Trim(),
            Status = RepairOrderStatus.Received,
            IsUrgent = !model.IsWarrantyClaim && model.IsUrgent,
            IsWarrantyClaim = model.IsWarrantyClaim,
            PreviousOrderCode = model.IsWarrantyClaim ? model.PreviousOrderCode?.Trim().ToUpperInvariant() : null,
            CreatedAt = _dateTimeProvider.UtcNow
        };

        await _orderRepository.AddAsync(order);
        await _orderRepository.SaveChangesAsync();

        order.Customer = customer;
        order.Device = device;
        return order;
    }

    public async Task<RepairOrder> AssignTechnicianAsync(int orderId, int technicianId)
    {
        var order = await _orderRepository.GetByIdAsync(orderId)
            ?? throw new KeyNotFoundException($"Заявку #{orderId} не знайдено.");

        if (!order.Status.IsActive())
        {
            throw new InvalidOperationException("Неможливо призначити майстра для закритої або скасованої заявки.");
        }

        if (order.TechnicianId != technicianId)
        {
            await _technicianService.ValidateCanAssignAsync(technicianId);
            order.TechnicianId = technicianId;
            await _orderRepository.UpdateAsync(order);
            await _orderRepository.SaveChangesAsync();
        }

        return order;
    }

    public async Task<RepairOrder> ChangeStatusAsync(int orderId, RepairOrderStatus nextStatus, string? notes = null)
    {
        var order = await _orderRepository.GetByIdAsync(orderId)
            ?? throw new KeyNotFoundException($"Заявку #{orderId} не знайдено.");

        _statusService.ValidateTransition(order.Status, nextStatus);

        order.Status = nextStatus;
        if (!string.IsNullOrWhiteSpace(notes))
        {
            order.MasterNotes = notes.Trim();
        }

        if (nextStatus == RepairOrderStatus.Ready)
        {
            order.CompletedAt = _dateTimeProvider.UtcNow;
        }
        else if (nextStatus == RepairOrderStatus.Issued)
        {
            order.IssuedAt = _dateTimeProvider.UtcNow;
        }

        await _orderRepository.UpdateAsync(order);
        await _orderRepository.SaveChangesAsync();
        return order;
    }

    public async Task<RepairOrder> AttachSparePartAsync(int orderId, int sparePartId, int quantity)
    {
        var order = await _orderRepository.GetByIdAsync(orderId)
            ?? throw new KeyNotFoundException($"Заявку #{orderId} не знайдено.");

        if (!order.Status.IsActive())
        {
            throw new InvalidOperationException("Неможливо додавати запчастини до закритої або скасованої заявки.");
        }

        var part = await _inventoryService.ConsumePartAsync(sparePartId, quantity);

        order.SparePartId = part.Id;
        order.SparePartQuantity += quantity;
        order.PartsCost += part.UnitPrice * quantity;

        await RecalculateOrderPricingAsync(order);

        await _orderRepository.UpdateAsync(order);
        await _orderRepository.SaveChangesAsync();
        return order;
    }

    public async Task<RepairOrder> UpdateLaborCostAsync(int orderId, decimal laborCost)
    {
        var order = await _orderRepository.GetByIdAsync(orderId)
            ?? throw new KeyNotFoundException($"Заявку #{orderId} не знайдено.");

        if (!order.Status.IsActive())
        {
            throw new InvalidOperationException("Неможливо змінювати вартість закритої або скасованої заявки.");
        }

        order.LaborCost = laborCost;
        await RecalculateOrderPricingAsync(order);

        await _orderRepository.UpdateAsync(order);
        await _orderRepository.SaveChangesAsync();
        return order;
    }

    public async Task<RepairOrder?> TrackByCodeAsync(string trackingCode)
    {
        if (string.IsNullOrWhiteSpace(trackingCode))
        {
            return null;
        }

        return await _orderRepository.GetByTrackingCodeAsync(trackingCode);
    }

    public Task<int> GetCustomerCompletedCountAsync(int customerId) =>
        _orderRepository.CountCompletedByCustomerAsync(customerId);

    private async Task RecalculateOrderPricingAsync(RepairOrder order)
    {
        var completedOrders = await _orderRepository.CountCompletedByCustomerAsync(order.CustomerId);
        var breakdown = _pricingService.CalculatePrice(
            order.LaborCost,
            order.PartsCost,
            order.IsUrgent,
            completedOrders,
            order.IsWarrantyClaim);

        order.UrgencySurcharge = breakdown.UrgencySurcharge;
        order.LoyaltyDiscount = breakdown.LoyaltyDiscount;
        order.TotalCost = breakdown.TotalCost;
    }
}
