using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FixTrack.Web.Models;

public class RepairOrder
{
    public int Id { get; set; }

    [Required]
    [StringLength(30)]
    public string TrackingCode { get; set; } = string.Empty;

    public int CustomerId { get; set; }
    public Customer? Customer { get; set; }

    public int DeviceId { get; set; }
    public Device? Device { get; set; }

    public int? TechnicianId { get; set; }
    public Technician? Technician { get; set; }

    public int? SparePartId { get; set; }
    public SparePart? SparePart { get; set; }

    public int SparePartQuantity { get; set; }

    [Required(ErrorMessage = "Опишіть несправність пристрою.")]
    [StringLength(1000, MinimumLength = 10, ErrorMessage = "Опис несправності має містити від 10 до 1000 символів.")]
    public string ProblemDescription { get; set; } = string.Empty;

    public RepairOrderStatus Status { get; set; } = RepairOrderStatus.Received;

    public bool IsUrgent { get; set; }

    public bool IsWarrantyClaim { get; set; }

    [StringLength(30)]
    public string? PreviousOrderCode { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal LaborCost { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal PartsCost { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal UrgencySurcharge { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal LoyaltyDiscount { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal TotalCost { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; }
    public DateTime? IssuedAt { get; set; }

    [StringLength(500)]
    public string? MasterNotes { get; set; }
}
