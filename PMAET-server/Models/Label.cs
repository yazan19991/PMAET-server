using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PMAET_server.Models
{
    public class lable
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        
        
        public int HouseholdId { get; set; }
        [ForeignKey(nameof(HouseholdId))]
        public Household Household { get; set; }

        public DateTime CreatedAtUtc { get; set; }
        
        public int CreatedByUserId { get; set; }
        [ForeignKey(nameof(CreatedByUserId))]
        public User User { get; set; }
    }
}
