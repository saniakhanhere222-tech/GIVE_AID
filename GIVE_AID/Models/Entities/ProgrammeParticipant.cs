using System.ComponentModel.DataAnnotations;

namespace GIVE_AID.Models.Entities;

public class ProgrammeParticipant
{
    public int Id { get; set; }
    public int ProgrammeId { get; set; }
    public Programme? Programme { get; set; }
    public int UserId { get; set; }
    public AppUser? User { get; set; }

    [StringLength(20)] public string? ContactNumber { get; set; }
    [StringLength(1000)] public string? Message { get; set; }
    public ParticipationStatus Status { get; set; } = ParticipationStatus.Pending;
    [StringLength(500)] public string? AdminRemark { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}