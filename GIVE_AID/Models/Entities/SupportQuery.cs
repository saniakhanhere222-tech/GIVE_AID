using System.ComponentModel.DataAnnotations;

namespace GIVE_AID.Models.Entities;

public class SupportQuery
{
    public int Id { get; set; }
    public int? UserId { get; set; }          // bina login wale visitor ke liye khali
    public AppUser? User { get; set; }

    [Required, StringLength(100)] public string Name { get; set; } = string.Empty;
    [Required, EmailAddress, StringLength(150)] public string Email { get; set; } = string.Empty;
    public HelpCategory Subject { get; set; } = HelpCategory.GeneralQueries;
    [Required, StringLength(2000)] public string Message { get; set; } = string.Empty;
    public QueryStatus Status { get; set; } = QueryStatus.Open;
    [StringLength(2000)] public string? Reply { get; set; }
    public DateTime? RepliedAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}