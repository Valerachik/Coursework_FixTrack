using FixTrack.Web.Services;
using Xunit;

namespace FixTrack.UnitTests;

public class PricingServiceTests
{
    private readonly PricingService _sut = new();

    [Fact]
    public void CalculatePrice_UrgentRepair_AddsThirtyPercentSurcharge()
    {
        // Arrange
        decimal labor = 1000m;
        decimal parts = 500m;

        // Act
        var breakdown = _sut.CalculatePrice(labor, parts, isUrgent: true, completedOrdersCount: 1, isWarrantyClaim: false);

        // Assert
        Assert.Equal(1950m, breakdown.TotalCost);
    }

    [Fact]
    public void IsLoyalCustomer_TwoCompletedOrders_BoundaryReturnsFalse()
    {
        // Arrange
        const int completedOrders = 2;

        // Act
        var isLoyal = _sut.IsLoyalCustomer(completedOrders);

        // Assert
        Assert.False(isLoyal);
    }

    [Fact]
    public void CalculatePrice_ThreeCompletedOrders_BoundaryAppliesTenPercentDiscount()
    {
        // Arrange
        const int completedOrders = 3;

        // Act
        var breakdown = _sut.CalculatePrice(1000m, 0m, isUrgent: false, completedOrdersCount: completedOrders, isWarrantyClaim: false);

        // Assert
        Assert.Equal(900m, breakdown.TotalCost);
    }

    [Fact]
    public void CalculatePrice_WarrantyClaim_SetsTotalCostToZero()
    {
        // Arrange
        decimal labor = 1500m;
        decimal parts = 2400m;

        // Act
        var breakdown = _sut.CalculatePrice(labor, parts, isUrgent: true, completedOrdersCount: 0, isWarrantyClaim: true);

        // Assert
        Assert.Equal(0m, breakdown.TotalCost);
    }

    [Fact]
    public void CalculatePrice_NegativeLaborCost_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        decimal negativeLabor = -100m;

        // Act
        Action act = () => _sut.CalculatePrice(negativeLabor, 500m, isUrgent: false, completedOrdersCount: 0, isWarrantyClaim: false);

        // Assert
        Assert.Throws<ArgumentOutOfRangeException>(act);
    }
}