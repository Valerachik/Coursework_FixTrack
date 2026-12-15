using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FixTrack.Web.Models;

public class SparePart
{
    public const int CriticalStockThreshold = 3;

    public int Id { get; set; }

    [Required(ErrorMessage = "Вкажіть назву запчастини.")]
    [StringLength(120, MinimumLength = 2, ErrorMessage = "Назва має містити від 2 до 120 символів.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Вкажіть артикул (SKU).")]
    [StringLength(40)]
    public string Sku { get; set; } = string.Empty;

    [Required(ErrorMessage = "Вкажіть категорію запчастини.")]
    [StringLength(60)]
    public string Category { get; set; } = string.Empty;

    [Range(0, 10000, ErrorMessage = "Кількість на складі має бути від 0 до 10000.")]
    public int StockQuantity { get; set; }

    [Range(typeof(decimal), "0.01", "1000000", ErrorMessage = "Ціна має бути більшою за 0.")]
    [Column(TypeName = "decimal(10,2)")]
    public decimal UnitPrice { get; set; }

    [NotMapped]
    public bool IsCriticalStock => StockQuantity <= CriticalStockThreshold;

    public ICollection<RepairOrder> RepairOrders { get; set; } = new List<RepairOrder>();
}
