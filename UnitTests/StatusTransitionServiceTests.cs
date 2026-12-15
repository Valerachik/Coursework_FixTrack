using FixTrack.Web.Models;
using FixTrack.Web.Services;
using Xunit;

namespace FixTrack.UnitTests;

public class StatusTransitionServiceTests
{
    private readonly StatusTransitionService _sut = new();

    [Theory]
    [InlineData(RepairOrderStatus.Received, RepairOrderStatus.Diagnosing)]
    [InlineData(RepairOrderStatus.InProgress, RepairOrderStatus.Ready)]
    public void CanTransition_ValidSequentialStep_ReturnsTrue(RepairOrderStatus from, RepairOrderStatus to)
    {
        // Arrange
        var currentStatus = from;
        var targetStatus = to;

        // Act
        var canTransition = _sut.CanTransition(currentStatus, targetStatus);

        // Assert
        Assert.True(canTransition);
    }

    [Fact]
    public void ValidateTransition_SkippingStage_ThrowsInvalidOperationException()
    {
        // Arrange
        var current = RepairOrderStatus.Received;
        var next = RepairOrderStatus.Ready;

        // Act
        Action act = () => _sut.ValidateTransition(current, next);

        // Assert
        Assert.Throws<InvalidOperationException>(act);
    }

    [Fact]
    public void GetAllowedNextStatuses_InProgress_DoesNotContainPreviousStatus()
    {
        // Arrange
        var current = RepairOrderStatus.InProgress;

        // Act
        var allowed = _sut.GetAllowedNextStatuses(current);

        // Assert
        Assert.DoesNotContain(RepairOrderStatus.Diagnosing, allowed);
    }

    [Fact]
    public void GetAllowedNextStatuses_ReadyStatus_ReturnsSingleStatus()
    {
        // Arrange
        var current = RepairOrderStatus.Ready;

        // Act
        var allowed = _sut.GetAllowedNextStatuses(current);

        // Assert
        Assert.Single(allowed);
    }

    [Fact]
    public void GetAllowedNextStatuses_IssuedStatus_ReturnsEmptyCollection()
    {
        // Arrange
        var terminalStatus = RepairOrderStatus.Issued;

        // Act
        var allowed = _sut.GetAllowedNextStatuses(terminalStatus);

        // Assert
        Assert.Empty(allowed);
    }
}