using FixTrack.Web.Models;

namespace FixTrack.Web.Services;

public interface IPricingService
{
    bool IsLoyalCustomer(int completedOrdersCount);
    PriceBreakdown CalculatePrice(decimal laborCost, decimal partsCost, bool isUrgent, int completedOrdersCount, bool isWarrantyClaim);
}

/// <summary>
/// Фіча 4: Калькуляція вартості ремонту.
/// робота + запчастини + 30% за терміновість - 10% знижки постійним клієнтам.
/// Для підтвердженого гарантійного ремонту вартість для клієнта становить 0 грн.
/// </summary>
public class PricingService : IPricingService
{
    public const decimal UrgencyMarkupRate = 0.30m;
    public const decimal LoyaltyDiscountRate = 0.10m;
    public const int LoyaltyMinCompletedOrders = 3;

    public bool IsLoyalCustomer(int completedOrdersCount)
    {
        if (completedOrdersCount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(completedOrdersCount), "Кількість завершених ремонтів не може бути від'ємною.");
        }

        return completedOrdersCount >= LoyaltyMinCompletedOrders;
    }

    public PriceBreakdown CalculatePrice(
        decimal laborCost,
        decimal partsCost,
        bool isUrgent,
        int completedOrdersCount,
        bool isWarrantyClaim)
    {
        if (laborCost < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(laborCost), "Вартість робіт не може бути від'ємною.");
        }

        if (partsCost < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(partsCost), "Вартість запчастин не може бути від'ємною.");
        }

        if (completedOrdersCount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(completedOrdersCount), "Кількість завершених ремонтів не може бути від'ємною.");
        }

        var subtotal = decimal.Round(laborCost + partsCost, 2, MidpointRounding.AwayFromZero);

        if (isWarrantyClaim)
        {
            return new PriceBreakdown
            {
                LaborCost = laborCost,
                PartsCost = partsCost,
                Subtotal = subtotal,
                UrgencySurcharge = 0m,
                LoyaltyDiscount = 0m,
                TotalCost = 0m,
                LoyaltyDiscountApplied = false,
                IsWarrantyFree = true
            };
        }

        var urgencySurcharge = isUrgent
            ? decimal.Round(subtotal * UrgencyMarkupRate, 2, MidpointRounding.AwayFromZero)
            : 0m;

        var preDiscountTotal = subtotal + urgencySurcharge;
        var isLoyal = IsLoyalCustomer(completedOrdersCount);
        var loyaltyDiscount = isLoyal
            ? decimal.Round(preDiscountTotal * LoyaltyDiscountRate, 2, MidpointRounding.AwayFromZero)
            : 0m;

        var total = decimal.Round(preDiscountTotal - loyaltyDiscount, 2, MidpointRounding.AwayFromZero);

        return new PriceBreakdown
        {
            LaborCost = laborCost,
            PartsCost = partsCost,
            Subtotal = subtotal,
            UrgencySurcharge = urgencySurcharge,
            LoyaltyDiscount = loyaltyDiscount,
            TotalCost = total,
            LoyaltyDiscountApplied = isLoyal && loyaltyDiscount > 0,
            IsWarrantyFree = false
        };
    }
}
