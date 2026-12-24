using System.ComponentModel.DataAnnotations;

namespace GIVE_AID.Models.Entities;

public class Faq
{
    public int Id { get; set; }
    [Required, StringLength(250)] public string Question { get; set; } = string.Empty;
    [Required] public string Answer { get; set; } = string.Empty;
    public HelpCategory Category { get; set; } = HelpCategory.GeneralQueries;
    public bool IsActive { get; set; } = true;
}