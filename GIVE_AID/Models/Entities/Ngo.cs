using System.ComponentModel.DataAnnotations;

namespace GIVE_AID.Models.Entities;

public class Ngo
{
    public int Id { get; set; }
    [Required, StringLength(150)] public string Name { get; set; } = string.Empty;
    [StringLength(300)] public string? LogoPath { get; set; }
    [Required] public string Description { get; set; } = string.Empty;
    [Required, EmailAddress, StringLength(150)] public string Email { get; set; } = string.Empty;
    [Required, StringLength(20)] public string ContactNumber { get; set; } = string.Empty;
    [Required, StringLength(250)] public string Address { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public ICollection<NgoCause> NgoCauses { get; set; } = new List<NgoCause>();
    public ICollection<Programme> Programmes { get; set; } = new List<Programme>();
}