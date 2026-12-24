using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GIVE_AID.Models.Entities;

public class Donation
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public AppUser? User { get; set; }
    public int CauseId { get; set; }
    public Cause? Cause { get; set; }

    [Column(TypeName = "decimal(18,2)")] public decimal Amount { get; set; }
    public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.Card;
    [StringLength(100)] public string? CardholderName { get; set; }
    [StringLength(4)] public string? CardLast4 { get; set; }   // sirf aakhri 4 digits
    [Required, StringLength(40)] public string TransactionReference { get; set; } = string.Empty;
    public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Pending;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}