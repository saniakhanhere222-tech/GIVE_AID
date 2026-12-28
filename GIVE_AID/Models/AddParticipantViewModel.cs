using System.ComponentModel.DataAnnotations;
using GIVE_AID.Models.Entities;

namespace GIVE_AID.Models;

public class AddParticipantViewModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Programme select karein.")] public int ProgrammeId { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "User select karein.")] public int UserId { get; set; }
    [StringLength(20)] public string? ContactNumber { get; set; }
    [StringLength(1000)] public string? Message { get; set; }
    public ParticipationStatus Status { get; set; }
    [StringLength(500)] public string? AdminRemark { get; set; }
}

public class EditParticipantViewModel
{
    public int Id { get; set; }
    [StringLength(20)] public string? ContactNumber { get; set; }
    [StringLength(1000)] public string? Message { get; set; }
    public ParticipationStatus Status { get; set; }
    [StringLength(500)] public string? AdminRemark { get; set; }
}