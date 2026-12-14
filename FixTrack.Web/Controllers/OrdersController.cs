using FixTrack.Web.Models;
using FixTrack.Web.Repositories;
using FixTrack.Web.Services;
using FixTrack.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace FixTrack.Web.Controllers;

public class OrdersController : Controller
{
    private readonly IRepairOrderRepository _orderRepository;
    private readonly ITechnicianRepository _technicianRepository;
    private readonly ISparePartRepository _sparePartRepository;
    private readonly IRepairOrderService _orderService;
    private readonly IStatusTransitionService _statusService;
    private readonly IPricingService _pricingService;

    public OrdersController(
        IRepairOrderRepository orderRepository,
        ITechnicianRepository technicianRepository,
        ISparePartRepository sparePartRepository,
        IRepairOrderService orderService,
        IStatusTransitionService statusService,
        IPricingService pricingService)
    {
        _orderRepository = orderRepository;
        _technicianRepository = technicianRepository;
        _sparePartRepository = sparePartRepository;
        _orderService = orderService;
        _statusService = statusService;
        _pricingService = pricingService;
    }

    public async Task<IActionResult> Index(RepairOrderStatus? status = null, string? search = null)
    {
        var orders = await _orderRepository.GetAllAsync(status, search);
        ViewBag.SelectedStatus = status;
        ViewBag.SearchTerm = search;
        return View(orders);
    }

    public async Task<IActionResult> Details(int id)
    {
        var order = await _orderRepository.GetByIdAsync(id);
        if (order is null)
        {
            return NotFound();
        }

        var technicians = await _technicianRepository.GetAllAsync();
        var workloadItems = new List<TechnicianWorkloadItem>();
        foreach (var tech in technicians)
        {
            var count = await _orderRepository.CountActiveByTechnicianAsync(tech.Id);
            workloadItems.Add(new TechnicianWorkloadItem
            {
                Technician = tech,
                ActiveOrdersCount = count,
                MaxCapacity = TechnicianService.MaxActiveOrdersPerTechnician
            });
        }

        var parts = await _sparePartRepository.GetAllAsync();
        var completedOrders = await _orderRepository.CountCompletedByCustomerAsync(order.CustomerId);

        var vm = new OrderDetailsViewModel
        {
            Order = order,
            Technicians = workloadItems,
            SpareParts = parts,
            AllowedNextStatuses = _statusService.GetAllowedNextStatuses(order.Status),
            CustomerCompletedOrders = completedOrders,
            IsLoyalCustomer = _pricingService.IsLoyalCustomer(completedOrders)
        };

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AssignTechnician(int id, int technicianId)
    {
        try
        {
            await _orderService.AssignTechnicianAsync(id, technicianId);
            TempData["SuccessMessage"] = "Майстра успішно призначено на заявку.";
        }
        catch (Exception ex) when (ex is InvalidOperationException or KeyNotFoundException)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeStatus(int id, RepairOrderStatus nextStatus, string? notes)
    {
        try
        {
            await _orderService.ChangeStatusAsync(id, nextStatus, notes);
            TempData["SuccessMessage"] = $"Статус заявки змінено на «{nextStatus.ToDisplayName()}».";
        }
        catch (Exception ex) when (ex is InvalidOperationException or KeyNotFoundException)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AttachSparePart(int id, int sparePartId, int quantity)
    {
        try
        {
            await _orderService.AttachSparePartAsync(id, sparePartId, quantity);
            TempData["SuccessMessage"] = "Запчастину списано зі складу та додано до вартості ремонту.";
        }
        catch (Exception ex) when (ex is InvalidOperationException or ArgumentOutOfRangeException or KeyNotFoundException)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateLaborCost(int id, decimal laborCost)
    {
        try
        {
            await _orderService.UpdateLaborCostAsync(id, laborCost);
            TempData["SuccessMessage"] = "Вартість робіт оновлено та фінальну суму перераховано.";
        }
        catch (Exception ex) when (ex is InvalidOperationException or ArgumentOutOfRangeException or KeyNotFoundException)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(Details), new { id });
    }
}
