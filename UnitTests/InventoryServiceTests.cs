using FixTrack.Web.Models;
using FixTrack.Web.Repositories;
using FixTrack.Web.Services;
using Moq;
using Xunit;

namespace FixTrack.UnitTests;

public class InventoryServiceTests
{
    private readonly Mock<ISparePartRepository> _partRepoMock = new();
    private readonly InventoryService _sut;

    public InventoryServiceTests()
    {
        _sut = new InventoryService(_partRepoMock.Object);
    }

    [Fact]
    public void IsCriticalStock_ExactThresholdThree_ReturnsTrue()
    {
        // Arrange
        const int boundaryStock = 3;

        // Act
        var isCritical = _sut.IsCriticalStock(boundaryStock);

        // Assert
        Assert.True(isCritical);
    }

    [Fact]
    public void IsCriticalStock_AboveThresholdFour_ReturnsFalse()
    {
        // Arrange
        const int aboveBoundary = 4;

        // Act
        var isCritical = _sut.IsCriticalStock(aboveBoundary);

        // Assert
        Assert.False(isCritical);
    }

    [Fact]
    public async Task ConsumePartAsync_ValidQuantity_DecreasesStockQuantity()
    {
        // Arrange
        var part = new SparePart { Id = 1, Name = "Дисплей OLED", Sku = "DSP-001", StockQuantity = 8, UnitPrice = 2400m };
        _partRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(part);

        // Act
        var updated = await _sut.ConsumePartAsync(1, 2);

        // Assert
        Assert.Equal(6, updated.StockQuantity);
    }

    [Fact]
    public async Task ConsumePartAsync_ExactRemainingStock_BoundaryReachesZero()
    {
        // Arrange
        var part = new SparePart { Id = 2, Name = "Батарея", Sku = "BAT-002", StockQuantity = 3, UnitPrice = 850m };
        _partRepoMock.Setup(r => r.GetByIdAsync(2)).ReturnsAsync(part);

        // Act
        var updated = await _sut.ConsumePartAsync(2, 3);

        // Assert
        Assert.Equal(0, updated.StockQuantity);
    }

    [Fact]
    public async Task ConsumePartAsync_MoreThanAvailableStock_ThrowsInvalidOperationException()
    {
        // Arrange
        var part = new SparePart { Id = 5, Name = "USB-C порт", Sku = "PRT-005", StockQuantity = 1, UnitPrice = 320m };
        _partRepoMock.Setup(r => r.GetByIdAsync(5)).ReturnsAsync(part);

        // Act
        Func<Task> act = () => _sut.ConsumePartAsync(5, 2);

        // Assert
        await Assert.ThrowsAsync<InvalidOperationException>(act);
    }

    [Fact]
    public async Task GetCriticalStockPartsAsync_WhenCriticalPartsExist_ReturnsNotEmptyList()
    {
        // Arrange
        var criticalParts = new List<SparePart>
        {
            new() { Id = 2, Name = "Акумулятор", StockQuantity = 2 },
            new() { Id = 3, Name = "Клавіатура", StockQuantity = 3 }
        };
        _partRepoMock.Setup(r => r.GetCriticalStockAsync()).ReturnsAsync(criticalParts);

        // Act
        var result = await _sut.GetCriticalStockPartsAsync();

        // Assert
        Assert.NotEmpty(result);
    }
}