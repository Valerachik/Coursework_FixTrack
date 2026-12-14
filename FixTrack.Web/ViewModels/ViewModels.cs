using System.ComponentModel.DataAnnotations;
using FixTrack.Web.Models;

namespace FixTrack.Web.ViewModels;

public class CustomerOrderCreateViewModel
{
    [Required(ErrorMessage = "Вкажіть ваше ПІБ.")]
    [StringLength(120, MinimumLength = 2, ErrorMessage = "ПІБ має містити від 2 до 120 символів.")]
    [Display(Name = "ПІБ замовника")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Вкажіть номер телефону.")]
    [RegularExpression(@"^\+?[0-9\s\-\(\)]{10,18}$", ErrorMessage = "Введіть коректний номер телефону (наприклад, +380671234567).")]
    [Display(Name = "Телефон")]
    public string Phone { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Некоректний формат електронної пошти.")]
    [Display(Name = "Email (необов'язково)")]
    public string? Email { get; set; }

    [Required(ErrorMessage = "Оберіть категорію пристрою.")]
    [Display(Name = "Категорія пристрою")]
    public string DeviceCategory { get; set; } = string.Empty;

    [Required(ErrorMessage = "Вкажіть бренд пристрою.")]
    [StringLength(60, MinimumLength = 2, ErrorMessage = "Бренд має містити від 2 до 60 символів.")]
    [Display(Name = "Бренд")]
    public string DeviceBrand { get; set; } = string.Empty;

    [Required(ErrorMessage = "Вкажіть модель пристрою.")]
    [StringLength(80, MinimumLength = 1, ErrorMessage = "Модель має містити від 1 до 80 символів.")]
    [Display(Name = "Модель")]
    public string DeviceModel { get; set; } = string.Empty;

    [Required(ErrorMessage = "Вкажіть серійний номер пристрою.")]
    [StringLength(60, MinimumLength = 4, ErrorMessage = "Серійний номер має містити мінімум 4 символи.")]
    [Display(Name = "Серійний номер")]
    public string SerialNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Опишіть несправність пристрою.")]
    [StringLength(1000, MinimumLength = 10, ErrorMessage = "Опис несправності має містити щонайменше 10 символів.")]
    [Display(Name = "Опис несправності")]
    public string ProblemDescription { get; set; } = string.Empty;

    [Display(Name = "Терміновий ремонт (+30% до вартості, до 24 годин)")]
    public bool IsUrgent { get; set; }

    [Display(Name = "Звернення по гарантії (протягом 90 днів з видачі)")]
    public bool IsWarrantyClaim { get; set; }

    [Display(Name = "Код попередньої заявки (для гарантії)")]
    public string? PreviousOrderCode { get; set; }
}

public class OrderConfirmationViewModel
{
    public RepairOrder Order { get; set; } = null!;
    public int CompletedOrdersCount { get; set; }
    public bool IsLoyalCustomer { get; set; }
}

public class TrackOrderViewModel
{
    public string? SearchCode { get; set; }
    public RepairOrder? Order { get; set; }
    public bool Searched { get; set; }
    public string? ErrorMessage { get; set; }
    public int CustomerCompletedOrders { get; set; }
}

public class LoginViewModel
{
    [Required(ErrorMessage = "Введіть логін.")]
    [Display(Name = "Логін")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введіть пароль.")]
    [DataType(DataType.Password)]
    [Display(Name = "Пароль")]
    public string Password { get; set; } = string.Empty;

    public string? ReturnUrl { get; set; }
}

public class WorkshopDashboardViewModel
{
    public int ActiveOrdersCount { get; set; }
    public int ReadyForPickupCount { get; set; }
    public int CompletedOrdersCount { get; set; }
    public int CriticalPartsCount { get; set; }
    public List<RepairOrder> RecentActiveOrders { get; set; } = new();
    public List<SparePart> CriticalParts { get; set; } = new();
    public List<TechnicianWorkloadItem> TechnicianWorkloads { get; set; } = new();
}

public class TechnicianWorkloadItem
{
    public Technician Technician { get; set; } = null!;
    public int ActiveOrdersCount { get; set; }
    public int MaxCapacity { get; set; } = 5;
}

public class OrderDetailsViewModel
{
    public RepairOrder Order { get; set; } = null!;
    public List<TechnicianWorkloadItem> Technicians { get; set; } = new();
    public List<SparePart> SpareParts { get; set; } = new();
    public IReadOnlyCollection<RepairOrderStatus> AllowedNextStatuses { get; set; } = Array.Empty<RepairOrderStatus>();
    public int CustomerCompletedOrders { get; set; }
    public bool IsLoyalCustomer { get; set; }
}

public class CustomerSummaryViewModel
{
    public Customer Customer { get; set; } = null!;
    public int TotalOrders { get; set; }
    public int CompletedOrders { get; set; }
    public bool IsLoyalCustomer { get; set; }
}
