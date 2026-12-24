using System.ComponentModel.DataAnnotations;

namespace GIVE_AID.Models.Entities;

public class Cause
{
    public int Id { get; set; }
    [Required, StringLength(100)] public string Name { get; set; } = string.Empty;
    [Required, StringLength(250)] public string Description { get; set; } = string.Empty;
    [StringLength(300)] public string? IconPath { get; set; }
    [StringLength(300)] public string? ImagePath { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<NgoCause> NgoCauses { get; set; } = new List<NgoCause>();
    public ICollection<Programme> Programmes { get; set; } = new List<Programme>();
}