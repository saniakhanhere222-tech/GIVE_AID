
using GIVE_AID.Models.Entities;

namespace GIVE_AID.Models;

public class QueryManagementViewModel
{
    public List<SupportQuery> Queries { get; set; } = new();

    public int TotalQueries { get; set; }

    public int OpenQueries { get; set; }

    public int RepliedQueries { get; set; }
}
