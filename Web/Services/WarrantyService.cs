using FixTrack.Web.Models;
using FixTrack.Web.Repositories;

namespace FixTrack.Web.Services;

public interface IWarrantyService
{
    WarrantyValidationResult EvaluateWarranty(RepairOrder? previousOrder, string deviceSerialNumber, DateTime claimDateUtc);
    Task<WarrantyValidationResult> CheckWarrantyByCodeAsync(string previousOrderCode, string deviceSerialNumber);
}

/// <summary>
/// Фіча 5: Перевірка 90-денної гарантії з дати видачі попереднього замовлення.
/// </summary>
public class WarrantyService : IWarrantyService
{
    public const int WarrantyPeriodDays = 90;

    private readonly IRepairOrderRepository _orderRepository;
    private readonly IDateTimeProvider _dateTimeProvider;

    public WarrantyService(IRepairOrderRepository orderRepository, IDateTimeProvider dateTimeProvider)
    {
        _orderRepository = orderRepository;
        _dateTimeProvider = dateTimeProvider;
    }

    public WarrantyValidationResult EvaluateWarranty(RepairOrder? previousOrder, string deviceSerialNumber, DateTime claimDateUtc)
    {
        if (previousOrder is null)
        {
            return new WarrantyValidationResult
            {
                IsEligible = false,
                Message = "Попередню заявку з вказаним кодом не знайдено."
            };
        }

        if (previousOrder.Status != RepairOrderStatus.Issued || !previousOrder.IssuedAt.HasValue)
        {
            return new WarrantyValidationResult
            {
                IsEligible = false,
                Message = "Гарантія діє лише для завершених та виданих клієнту замовлень."
            };
        }

        if (previousOrder.Device != null &&
            !string.Equals(previousOrder.Device.SerialNumber.Trim(), deviceSerialNumber.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            return new WarrantyValidationResult
            {
                IsEligible = false,
                Message = "Серійний номер пристрою не збігається з попередньою заявкою."
            };
        }

        var daysSinceIssuance = (claimDateUtc.Date - previousOrder.IssuedAt.Value.Date).Days;

        if (daysSinceIssuance < 0)
        {
            return new WarrantyValidationResult
            {
                IsEligible = false,
                DaysSinceIssuance = daysSinceIssuance,
                Message = "Некоректна дата звернення (раніше дати видачі попереднього ремонту)."
            };
        }

        if (daysSinceIssuance <= WarrantyPeriodDays)
        {
            var remaining = WarrantyPeriodDays - daysSinceIssuance;
            return new WarrantyValidationResult
            {
                IsEligible = true,
                DaysSinceIssuance = daysSinceIssuance,
                DaysRemaining = remaining,
                Message = $"Гарантія дійсна (минуло {daysSinceIssuance} із {WarrantyPeriodDays} днів, залишилось {remaining} дн.). Ремонт безкоштовний."
            };
        }

        return new WarrantyValidationResult
        {
            IsEligible = false,
            DaysSinceIssuance = daysSinceIssuance,
            DaysRemaining = 0,
            Message = $"Термін 90-денної гарантії сплив (минуло {daysSinceIssuance} днів з моменту видачі)."
        };
    }

    public async Task<WarrantyValidationResult> CheckWarrantyByCodeAsync(string previousOrderCode, string deviceSerialNumber)
    {
        if (string.IsNullOrWhiteSpace(previousOrderCode))
        {
            return new WarrantyValidationResult
            {
                IsEligible = false,
                Message = "Для гарантійного звернення необхідно вказати код попередньої заявки."
            };
        }

        var previousOrder = await _orderRepository.GetByTrackingCodeAsync(previousOrderCode);
        return EvaluateWarranty(previousOrder, deviceSerialNumber, _dateTimeProvider.UtcNow);
    }
}
