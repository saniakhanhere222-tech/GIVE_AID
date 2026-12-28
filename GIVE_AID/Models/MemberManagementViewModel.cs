
using GIVE_AID.Models.Entities;

namespace GIVE_AID.Models
{
    public class MemberManagementViewModel
    {
        public List<AppUser> Members { get; set; } = new();

        public int TotalMembers { get; set; }

        public int ActiveMembers { get; set; }

        public int InactiveMembers { get; set; }
    }
}
