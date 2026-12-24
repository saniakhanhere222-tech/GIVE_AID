namespace GIVE_AID.Models.Entities;

public enum ParticipationStatus { Pending, Approved, Rejected }
public enum PaymentMethod { Card, JazzCash, EasyPaisa }
public enum PaymentStatus { Pending, Success, Failed }
public enum QueryStatus { Open, Replied }
public enum HelpCategory { DonationsAndPayments, AccountAndRegistration, NgoProgrammes, GeneralQueries }

public static class Roles
{
    public const string Admin = "Admin";
    public const string User = "User";
}