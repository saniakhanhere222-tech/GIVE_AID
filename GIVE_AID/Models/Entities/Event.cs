using System.ComponentModel.DataAnnotations;

namespace GIVE_AID.Models.Entities;

public class Event
{
    public int Id { get; set; }
    [Required, StringLength(150)] public string Title { get; set; } = string.Empty;
    [StringLength(200)] public string? Tagline { get; set; }
    public string? Description { get; set; }
    [StringLength(300)] public string? ImagePath { get; set; }
    [StringLength(150)] public string? Location { get; set; }
    public DateTime EventDate { get; set; }
    public bool IsActive { get; set; } = true;
}