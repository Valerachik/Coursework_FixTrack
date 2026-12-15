namespace FixTrack.Web.Models;

public enum RepairOrderStatus
{
    Received = 0,
    Diagnosing = 1,
    InProgress = 2,
    Ready = 3,
    Issued = 4,
    Cancelled = 5
}

public static class RepairOrderStatusExtensions
{
    public static string ToDisplayName(this RepairOrderStatus status) => status switch
    {
        RepairOrderStatus.Received => "Прийнято",
        RepairOrderStatus.Diagnosing => "Діагностика",
        RepairOrderStatus.InProgress => "В роботі",
        RepairOrderStatus.Ready => "Готово",
        RepairOrderStatus.Issued => "Видано",
        RepairOrderStatus.Cancelled => "Скасовано",
        _ => status.ToString()
    };

    public static string ToBadgeClass(this RepairOrderStatus status) => status switch
    {
        RepairOrderStatus.Received => "bg-secondary",
        RepairOrderStatus.Diagnosing => "bg-info text-dark",
        RepairOrderStatus.InProgress => "bg-primary",
        RepairOrderStatus.Ready => "bg-warning text-dark",
        RepairOrderStatus.Issued => "bg-success",
        RepairOrderStatus.Cancelled => "bg-danger",
        _ => "bg-dark"
    };

    public static bool IsActive(this RepairOrderStatus status) =>
        status is RepairOrderStatus.Received
            or RepairOrderStatus.Diagnosing
            or RepairOrderStatus.InProgress
            or RepairOrderStatus.Ready;
}
