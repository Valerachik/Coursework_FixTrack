namespace FixTrack.Web.Models;

public class PriceBreakdown
{
    public decimal LaborCost { get; init; }
    public decimal PartsCost { get; init; }
    public decimal Subtotal { get; init; }
    public decimal UrgencySurcharge { get; init; }
    public decimal LoyaltyDiscount { get; init; }
    public decimal TotalCost { get; init; }
    public bool LoyaltyDiscountApplied { get; init; }
    public bool IsWarrantyFree { get; init; }
}

public class WarrantyValidationResult
{
    public bool IsEligible { get; init; }
    public int? DaysSinceIssuance { get; init; }
    public int? DaysRemaining { get; init; }
    public string Message { get; init; } = string.Empty;
}
