
using System.ComponentModel.DataAnnotations;

namespace GIVE_AID.Models.Entities;

public class AppUser
{
    public int Id { get; set; }

    // Registration Information
    [Required, StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    [Required, StringLength(20)]
    public string Role { get; set; } = Roles.User;

    // Optional Profile Information
    [StringLength(300)]
    public string? ProfileImagePath { get; set; }

    [StringLength(20)]
    public string? PhoneNumber { get; set; }

    [StringLength(80)]
    public string? City { get; set; }

    [StringLength(250)]
    public string? Address { get; set; }

    [StringLength(100)]
    public string? Occupation { get; set; }

    [StringLength(150)]
    public string? Organization { get; set; }

    [StringLength(20)]
    public string? Gender { get; set; }

    public DateTime? DateOfBirth { get; set; }

    // Account Information
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Relationships
    public ICollection<Donation> Donations { get; set; } = new List<Donation>();

    public ICollection<ProgrammeParticipant> ProgrammeRequests { get; set; } = new List<ProgrammeParticipant>();
}
