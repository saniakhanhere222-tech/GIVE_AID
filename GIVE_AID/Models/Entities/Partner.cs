using System.ComponentModel.DataAnnotations;

namespace GIVE_AID.Models.Entities;

public class Partner
{
    public int Id { get; set; }
    [Required, StringLength(150)] public string Name { get; set; } = string.Empty;
    [StringLength(300)] public string? LogoPath { get; set; }
    public string? Description { get; set; }
    [StringLength(300)] public string? WebsiteUrl { get; set; }
    public bool IsActive { get; set; } = true;
}