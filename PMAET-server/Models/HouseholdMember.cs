using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PMAET_server.Models
{
    public enum HouseholdRole
    {
        Owner,
        User
    }
    public class HouseholdMember
    {
        public int UserId { get; set; }
        public User User { get; set; } = null!;

        public int HouseholdId { get; set; }
        public Household Household { get; set; } = null!;

        public HouseholdRole Role { get; set; }
    }
}
