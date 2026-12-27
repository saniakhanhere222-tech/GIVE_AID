using System.ComponentModel.DataAnnotations;

namespace GIVE_AID.Models;

public class AddCauseViewModel
{
    [Required, StringLength(100)]
    public string Name { get; set; } = "";

    [Required, StringLength(250)]
    public string Description { get; set; } = "";

    public bool IsActive { get; set; } = true;
}