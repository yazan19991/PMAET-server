using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PMAET_server.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string BaseUnit { get; set; }
        public int HouseholdId { get; set; }
        [ForeignKey(nameof(HouseholdId))]
        public Household Household { get; set; }

    }
}
