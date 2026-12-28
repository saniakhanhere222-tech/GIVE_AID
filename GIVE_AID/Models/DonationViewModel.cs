using System.ComponentModel.DataAnnotations;
using GIVE_AID.Models.Entities;

namespace GIVE_AID.Models;

// Fields submitted by the manual donation form
public class DonationViewModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Please select a donor.")]
    public int UserId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Please select a cause.")]
    public int CauseId { get; set; }

    [Range(1, 10000000, ErrorMessage = "Amount must be between 1 and 10,000,000.")]
    public decimal Amount { get; set; }

    public PaymentMethod PaymentMethod { get; set; }
}