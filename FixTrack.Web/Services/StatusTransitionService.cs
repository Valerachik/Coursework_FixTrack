using FixTrack.Web.Models;

namespace FixTrack.Web.Services;

public interface IStatusTransitionService
{
    bool CanTransition(RepairOrderStatus current, RepairOrderStatus next);
    IReadOnlyCollection<RepairOrderStatus> GetAllowedNextStatuses(RepairOrderStatus current);
    void ValidateTransition(RepairOrderStatus current, RepairOrderStatus next);
}

/// <summary>
/// Фіча 1: Жорсткий життєвий цикл статусів заявки на ремонт.
/// Прийнято -> Діагностика -> В роботі -> Готово -> Видано
/// також можливий Скасовано до статусу Видано/Готово.
/// </summary>
public class StatusTransitionService : IStatusTransitionService
{
    private static readonly Dictionary<RepairOrderStatus, RepairOrderStatus[]> AllowedTransitions = new()
    {
        [RepairOrderStatus.Received] = new[] { RepairOrderStatus.Diagnosing, RepairOrderStatus.Cancelled },
        [RepairOrderStatus.Diagnosing] = new[] { RepairOrderStatus.InProgress, RepairOrderStatus.Cancelled },
        [RepairOrderStatus.InProgress] = new[] { RepairOrderStatus.Ready, RepairOrderStatus.Cancelled },
        [RepairOrderStatus.Ready] = new[] { RepairOrderStatus.Issued },
        [RepairOrderStatus.Issued] = Array.Empty<RepairOrderStatus>(),
        [RepairOrderStatus.Cancelled] = Array.Empty<RepairOrderStatus>()
    };

    public bool CanTransition(RepairOrderStatus current, RepairOrderStatus next)
    {
        return AllowedTransitions.TryGetValue(current, out var allowed) && allowed.Contains(next);
    }

    public IReadOnlyCollection<RepairOrderStatus> GetAllowedNextStatuses(RepairOrderStatus current)
    {
        return AllowedTransitions.TryGetValue(current, out var allowed)
            ? allowed
            : Array.Empty<RepairOrderStatus>();
    }

    public void ValidateTransition(RepairOrderStatus current, RepairOrderStatus next)
    {
        if (current == next)
        {
            throw new InvalidOperationException($"Заявка вже перебуває у статусі «{current.ToDisplayName()}».");
        }

        if (!CanTransition(current, next))
        {
            throw new InvalidOperationException(
                $"Неприпустимий перехід статусу з «{current.ToDisplayName()}» у «{next.ToDisplayName()}». " +
                $"Дотримуйтесь послідовності етапів ремонту.");
        }
    }
}
