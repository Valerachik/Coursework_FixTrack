using System.ComponentModel.DataAnnotations;

namespace FixTrack.Web.Models;

public class Customer
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Вкажіть ПІБ клієнта.")]
    [StringLength(120, MinimumLength = 2, ErrorMessage = "ПІБ має містити від 2 до 120 символів.")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Вкажіть номер телефону.")]
    [Phone(ErrorMessage = "Некоректний формат номера телефону.")]
    [StringLength(25)]
    public string Phone { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Некоректний формат email.")]
    [StringLength(120)]
    public string? Email { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Device> Devices { get; set; } = new List<Device>();
    public ICollection<RepairOrder> RepairOrders { get; set; } = new List<RepairOrder>();
}
