
using System.ComponentModel.DataAnnotations;

namespace GIVE_AID.Models;

public class AddProgrammeViewModel
{
    public int Id { get; set; }

    [Required, Range(1, int.MaxValue)]
    public int NgoId { get; set; }

    [Required, Range(1, int.MaxValue)]
    public int CauseId { get; set; }

    [Required, StringLength(150)]
    public string Title { get; set; } = "";

    [Required, StringLength(250)]
    public string ShortDescription { get; set; } = "";

    public string? Description { get; set; }

    [Required, StringLength(150)]
    public string Location { get; set; } = "";

    [Required]
    public DateTime StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public bool IsActive { get; set; } = true;
}
