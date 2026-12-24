namespace GIVE_AID.Models.Entities;

public class NgoCause
{
    public int NgoId { get; set; }
    public Ngo? Ngo { get; set; }

    public int CauseId { get; set; }
    public Cause? Cause { get; set; }
}