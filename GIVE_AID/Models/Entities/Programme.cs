using System.ComponentModel.DataAnnotations;

namespace GIVE_AID.Models.Entities;

public class Programme
{
    public int Id { get; set; }
    public int NgoId { get; set; }
    public Ngo? Ngo { get; set; }
    public int CauseId { get; set; }
    public Cause? Cause { get; set; }

    [Required, StringLength(150)] public string Title { get; set; } = string.Empty;
    [Required, StringLength(250)] public string ShortDescription { get; set; } = string.Empty;
    public string? Description { get; set; }
    [StringLength(300)] public string? ImagePath { get; set; }
    [Required, StringLength(150)] public string Location { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<ProgrammeParticipant> Participants { get; set; } = new List<ProgrammeParticipant>();
}