using System.ComponentModel.DataAnnotations;

namespace FixTrack.Web.Models;

public class Device
{
    public int Id { get; set; }

    public int CustomerId { get; set; }
    public Customer? Customer { get; set; }

    [Required(ErrorMessage = "Оберіть категорію пристрою.")]
    [StringLength(60)]
    public string Category { get; set; } = string.Empty;

    [Required(ErrorMessage = "Вкажіть бренд пристрою.")]
    [StringLength(60)]
    public string Brand { get; set; } = string.Empty;

    [Required(ErrorMessage = "Вкажіть модель пристрою.")]
    [StringLength(80)]
    public string Model { get; set; } = string.Empty;

    [Required(ErrorMessage = "Вкажіть серійний номер пристрою.")]
    [StringLength(60, MinimumLength = 4, ErrorMessage = "Серійний номер має містити мінімум 4 символи.")]
    public string SerialNumber { get; set; } = string.Empty;

    public ICollection<RepairOrder> RepairOrders { get; set; } = new List<RepairOrder>();
}
