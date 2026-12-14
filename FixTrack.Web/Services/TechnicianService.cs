using FixTrack.Web.Models;
using FixTrack.Web.Repositories;

namespace FixTrack.Web.Services;

public interface ITechnicianService
{
    Task ValidateCanAssignAsync(int technicianId);
    Task DeleteTechnicianAsync(int technicianId);
    Task<int> GetActiveWorkloadAsync(int technicianId);
}

/// <summary>
/// Фіча 2: Контроль навантаження майстра: не більше 5 активних заявок одночасно,
/// а також захист від видалення майстра з незакритими заявками.
/// </summary>
public class TechnicianService : ITechnicianService
{
    public const int MaxActiveOrdersPerTechnician = 5;

    private readonly ITechnicianRepository _technicianRepository;
    private readonly IRepairOrderRepository _orderRepository;

    public TechnicianService(ITechnicianRepository technicianRepository, IRepairOrderRepository orderRepository)
    {
        _technicianRepository = technicianRepository;
        _orderRepository = orderRepository;
    }

    public async Task ValidateCanAssignAsync(int technicianId)
    {
        var technician = await _technicianRepository.GetByIdAsync(technicianId)
            ?? throw new KeyNotFoundException($"Майстра з ID {technicianId} не знайдено.");

        if (!technician.IsActive)
        {
            throw new InvalidOperationException($"Майстер {technician.FullName} наразі неактивний і не може приймати заявки.");
        }

        var activeCount = await _orderRepository.CountActiveByTechnicianAsync(technicianId);
        if (activeCount >= MaxActiveOrdersPerTechnician)
        {
            throw new InvalidOperationException(
                $"Майстер {technician.FullName} перевантажений ({activeCount}/{MaxActiveOrdersPerTechnician} активних заявок). Оберіть іншого майстра.");
        }
    }

    public async Task DeleteTechnicianAsync(int technicianId)
    {
        var technician = await _technicianRepository.GetByIdAsync(technicianId)
            ?? throw new KeyNotFoundException($"Майстра з ID {technicianId} не знайдено.");

        var activeCount = await _orderRepository.CountActiveByTechnicianAsync(technicianId);
        if (activeCount > 0)
        {
            throw new InvalidOperationException(
                $"Неможливо видалити майстра {technician.FullName}, оскільки за ним закріплено {activeCount} активних заявок.");
        }

        await _technicianRepository.DeleteAsync(technician);
        await _technicianRepository.SaveChangesAsync();
    }

    public Task<int> GetActiveWorkloadAsync(int technicianId) =>
        _orderRepository.CountActiveByTechnicianAsync(technicianId);
}
