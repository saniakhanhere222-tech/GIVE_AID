using System.ComponentModel.DataAnnotations;

namespace GIVE_AID.Models;

public class AddNgoViewModel
{
    [Required, StringLength(150)] public string Name { get; set; } = "";
    [Required, EmailAddress, StringLength(150)] public string Email { get; set; } = "";
    [Required, StringLength(20)] public string ContactNumber { get; set; } = "";
    [Required, StringLength(250)] public string Address { get; set; } = "";
    [Required] public string Description { get; set; } = "";
    public bool IsActive { get; set; } = true;
  
    public int Id { get; set; } // for edit, delete operations
}