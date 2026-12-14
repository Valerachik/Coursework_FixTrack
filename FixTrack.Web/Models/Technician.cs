using System.ComponentModel.DataAnnotations;

namespace FixTrack.Web.Models;

public class Technician
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Вкажіть ПІБ майстра.")]
    [StringLength(120, MinimumLength = 2, ErrorMessage = "ПІБ має містити від 2 до 120 символів.")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Вкажіть спеціалізацію майстра.")]
    [StringLength(100)]
    public string Specialization { get; set; } = string.Empty;

    [Required(ErrorMessage = "Вкажіть телефон майстра.")]
    [StringLength(25)]
    public string Phone { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public ICollection<RepairOrder> RepairOrders { get; set; } = new List<RepairOrder>();
}
