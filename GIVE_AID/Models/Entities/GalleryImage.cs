using System.ComponentModel.DataAnnotations;

namespace GIVE_AID.Models.Entities;

public class GalleryImage
{
    public int Id { get; set; }
    [Required, StringLength(300)] public string ImagePath { get; set; } = string.Empty;
    [StringLength(200)] public string? Title { get; set; }
    public bool IsActive { get; set; } = true;
}