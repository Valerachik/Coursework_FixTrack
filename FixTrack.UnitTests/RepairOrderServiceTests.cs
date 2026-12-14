using FixTrack.Web.Models;
using FixTrack.Web.Repositories;
using FixTrack.Web.Services;
using FixTrack.Web.ViewModels;
using Moq;
using Xunit;

namespace FixTrack.UnitTests;

public class RepairOrderServiceTests
{
    private readonly Mock<IRepairOrderRepository> _orderRepoMock = new();
    private readonly Mock<ICustomerRepository> _customerRepoMock = new();
    private readonly Mock<IDeviceRepository> _deviceRepoMock = new();
    private readonly Mock<IStatusTransitionService> _statusMock = new();
    private readonly Mock<ITechnicianService> _techServiceMock = new();
    private readonly Mock<IInventoryService> _inventoryMock = new();
    private readonly Mock<IPricingService> _pricingMock = new();
    private readonly Mock<IWarrantyService> _warrantyMock = new();
    private readonly Mock<IDateTimeProvider> _clockMock = new();
    private readonly RepairOrderService _sut;

    public RepairOrderServiceTests()
    {
        _clockMock.Setup(c => c.UtcNow).Returns(new DateTime(2026, 12, 11, 15, 0, 0, DateTimeKind.Utc));

        _sut = new RepairOrderService(
            _orderRepoMock.Object,
            _customerRepoMock.Object,
            _deviceRepoMock.Object,
            _statusMock.Object,
            _techServiceMock.Object,
            _inventoryMock.Object,
            _pricingMock.Object,
            _warrantyMock.Object,
            _clockMock.Object);
    }

    [Fact]
    public async Task CreateCustomerOrderAsync_NewCustomer_GeneratesFormattedTrackingCode()
    {
        // Arrange
        var vm = new CustomerOrderCreateViewModel
        {
            FullName = "Тарас Гнатюк",
            Phone = "+380679998877",
            DeviceCategory = "Ноутбук",
            DeviceBrand = "Dell",
            DeviceModel = "XPS 13",
            SerialNumber = "sn-dell-42",
            ProblemDescription = "Не заряджається батарея від штатного адаптера.",
            IsUrgent = true,
            IsWarrantyClaim = false
        };

        _customerRepoMock.Setup(r => r.GetByPhoneAsync(vm.Phone)).ReturnsAsync((Customer?)null);
        _deviceRepoMock.Setup(r => r.GetBySerialAndCustomerAsync(vm.SerialNumber, It.IsAny<int>())).ReturnsAsync((Device?)null);
        _orderRepoMock.Setup(r => r.GetNextSequenceNumberAsync()).ReturnsAsync(3042);

        // Act
        var order = await _sut.CreateCustomerOrderAsync(vm);

        // Assert
        Assert.Matches(@"^FX-\d{4}-\d{4}$", order.TrackingCode);
    }

    [Fact]
    public async Task ChangeStatusAsync_ToReady_SetsCompletedAtTimestamp()
    {
        // Arrange
        var order = new RepairOrder { Id = 10, Status = RepairOrderStatus.InProgress };
        _orderRepoMock.Setup(r => r.GetByIdAsync(10)).ReturnsAsync(order);

        // Act
        var updated = await _sut.ChangeStatusAsync(10, RepairOrderStatus.Ready, "Тестування пройдено");

        // Assert
        Assert.NotNull(updated.CompletedAt);
    }

    [Fact]
    public async Task AttachSparePartAsync_ValidOrder_CallsConsumePartOnce()
    {
        // Arrange
        var order = new RepairOrder
        {
            Id = 15,
            CustomerId = 1,
            Status = RepairOrderStatus.InProgress,
            LaborCost = 500m,
            PartsCost = 0m,
            IsUrgent = false,
            IsWarrantyClaim = false
        };
        var part = new SparePart { Id = 4, Name = "Кулер", StockQuantity = 10, UnitPrice = 450m };

        _orderRepoMock.Setup(r => r.GetByIdAsync(15)).ReturnsAsync(order);
        _inventoryMock.Setup(i => i.ConsumePartAsync(4, 2)).ReturnsAsync(part);
        _orderRepoMock.Setup(r => r.CountCompletedByCustomerAsync(1)).ReturnsAsync(3);
        _pricingMock.Setup(p => p.CalculatePrice(500m, 900m, false, 3, false))
            .Returns(new PriceBreakdown { TotalCost = 1260m });

        // Act
        await _sut.AttachSparePartAsync(15, 4, 2);

        // Assert
        _inventoryMock.Verify(i => i.ConsumePartAsync(4, 2), Times.Once);
    }
}