using FixTrack.Web.Models;
using FixTrack.Web.Repositories;
using FixTrack.Web.Services;
using Moq;
using Xunit;

namespace FixTrack.UnitTests;

public class WarrantyServiceTests
{
    private readonly Mock<IRepairOrderRepository> _orderRepoMock = new();
    private readonly Mock<IDateTimeProvider> _clockMock = new();
    private readonly WarrantyService _sut;

    public WarrantyServiceTests()
    {
        _sut = new WarrantyService(_orderRepoMock.Object, _clockMock.Object);
    }

    [Fact]
    public async Task CheckWarrantyByCodeAsync_Issued30DaysAgo_RemainingDaysInValidRange()
    {
        // Arrange
        var now = new DateTime(2026, 12, 11, 12, 0, 0, DateTimeKind.Utc);
        _clockMock.Setup(c => c.UtcNow).Returns(now);

        var prevOrder = new RepairOrder
        {
            TrackingCode = "FX-2026-1003",
            Status = RepairOrderStatus.Issued,
            IssuedAt = now.AddDays(-30),
            Device = new Device { SerialNumber = "SN-LEN-9901" }
        };
        _orderRepoMock.Setup(r => r.GetByTrackingCodeAsync("FX-2026-1003")).ReturnsAsync(prevOrder);

        // Act
        var result = await _sut.CheckWarrantyByCodeAsync("FX-2026-1003", "SN-LEN-9901");

        // Assert
        Assert.InRange(result.DaysRemaining!.Value, 1, WarrantyService.WarrantyPeriodDays);
    }

    [Fact]
    public void EvaluateWarranty_ExactBoundary90Days_IsEligible()
    {
        // Arrange
        var issuedDate = new DateTime(2026, 6, 1, 10, 0, 0, DateTimeKind.Utc);
        var claimDate = issuedDate.AddDays(90);
        var prevOrder = new RepairOrder
        {
            Status = RepairOrderStatus.Issued,
            IssuedAt = issuedDate,
            Device = new Device { SerialNumber = "SN-001" }
        };

        // Act
        var result = _sut.EvaluateWarranty(prevOrder, "SN-001", claimDate);

        // Assert
        Assert.True(result.IsEligible);
    }

    [Fact]
    public void EvaluateWarranty_Boundary91Days_ReturnsExpiredMessage()
    {
        // Arrange
        var issuedDate = new DateTime(2026, 6, 1, 10, 0, 0, DateTimeKind.Utc);
        var claimDate = issuedDate.AddDays(91);
        var prevOrder = new RepairOrder
        {
            Status = RepairOrderStatus.Issued,
            IssuedAt = issuedDate,
            Device = new Device { SerialNumber = "SN-001" }
        };

        // Act
        var result = _sut.EvaluateWarranty(prevOrder, "SN-001", claimDate);

        // Assert
        Assert.Contains("90-денної гарантії сплив", result.Message);
    }

    [Fact]
    public void EvaluateWarranty_DifferentSerialNumber_IsNotEligible()
    {
        // Arrange
        var now = DateTime.UtcNow;
        var prevOrder = new RepairOrder
        {
            Status = RepairOrderStatus.Issued,
            IssuedAt = now.AddDays(-10),
            Device = new Device { SerialNumber = "SN-ORIGINAL-111" }
        };

        // Act
        var result = _sut.EvaluateWarranty(prevOrder, "SN-OTHER-999", now);

        // Assert
        Assert.False(result.IsEligible);
    }
}