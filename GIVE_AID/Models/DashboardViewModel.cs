using GIVE_AID.Models.Entities;

namespace GIVE_AID.Models;

public class DashboardViewModel
{
    public int Members { get; set; }
    public int Ngos { get; set; }
    public decimal TotalDonations { get; set; }
    public int ActiveProgrammes { get; set; }

    // Chart data
    public List<string> Months { get; set; } = new();
    public List<decimal> MonthTotals { get; set; } = new();
    public List<string> CauseNames { get; set; } = new();
    public List<decimal> CauseTotals { get; set; } = new();

    public List<Donation> LatestDonors { get; set; } = new();
    public List<ActivityItem> Activities { get; set; } = new();
}

public record ActivityItem(string Icon, string Text, DateTime When);