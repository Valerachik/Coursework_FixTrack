using FixTrack.Web.Models;
using FixTrack.Web.Repositories;
using FixTrack.Web.Services;
using Moq;
using Xunit;

namespace FixTrack.UnitTests;

public class TechnicianServiceTests
{
    private readonly Mock<ITechnicianRepository> _techRepoMock = new();
    private readonly Mock<IRepairOrderRepository> _orderRepoMock = new();
    private readonly TechnicianService _sut;

    public TechnicianServiceTests()
    {
        _sut = new TechnicianService(_techRepoMock.Object, _orderRepoMock.Object);
    }

    [Fact]
    public async Task ValidateCanAssignAsync_FourActiveOrders_BoundaryDoesNotThrow()
    {
        // Arrange
        var tech = new Technician { Id = 1, FullName = "Андрій Савченко", IsActive = true };
        _techRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(tech);
        _orderRepoMock.Setup(r => r.CountActiveByTechnicianAsync(1)).ReturnsAsync(4);

        // Act
        var exception = await Record.ExceptionAsync(() => _sut.ValidateCanAssignAsync(1));

        // Assert
        Assert.Null(exception);
    }

    [Fact]
    public async Task ValidateCanAssignAsync_FiveActiveOrders_BoundaryThrowsInvalidOperationException()
    {
        // Arrange
        var tech = new Technician { Id = 2, FullName = "Сергій Ткаченко", IsActive = true };
        _techRepoMock.Setup(r => r.GetByIdAsync(2)).ReturnsAsync(tech);
        _orderRepoMock.Setup(r => r.CountActiveByTechnicianAsync(2)).ReturnsAsync(5);

        // Act
        Func<Task> act = () => _sut.ValidateCanAssignAsync(2);

        // Assert
        await Assert.ThrowsAsync<InvalidOperationException>(act);
    }

    [Fact]
    public async Task ValidateCanAssignAsync_InactiveTechnician_DoesNotCountActiveOrders()
    {
        // Arrange
        var tech = new Technician { Id = 3, FullName = "Олег Іванов", IsActive = false };
        _techRepoMock.Setup(r => r.GetByIdAsync(3)).ReturnsAsync(tech);

        // Act
        await Record.ExceptionAsync(() => _sut.ValidateCanAssignAsync(3));

        // Assert
        _orderRepoMock.Verify(r => r.CountActiveByTechnicianAsync(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task ValidateCanAssignAsync_NonExistingTechnician_ThrowsKeyNotFoundException()
    {
        // Arrange
        _techRepoMock.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Technician?)null);

        // Act
        Func<Task> act = () => _sut.ValidateCanAssignAsync(999);

        // Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(act);
    }

    [Fact]
    public async Task DeleteTechnicianAsync_NoActiveOrders_CallsDeleteOnce()
    {
        // Arrange
        var tech = new Technician { Id = 4, FullName = "Наталія Кравченко", IsActive = true };
        _techRepoMock.Setup(r => r.GetByIdAsync(4)).ReturnsAsync(tech);
        _orderRepoMock.Setup(r => r.CountActiveByTechnicianAsync(4)).ReturnsAsync(0);

        // Act
        await _sut.DeleteTechnicianAsync(4);

        // Assert
        _techRepoMock.Verify(r => r.DeleteAsync(tech), Times.Once);
    }
}