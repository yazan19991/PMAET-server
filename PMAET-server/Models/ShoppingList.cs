using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PMAET_server.Models
{
    public class ShoppingList
    {
        [Key]
        public int Id { get; set; }
        public int HouseholdId { get; set; }
        public Household Household { get; set; } = null!;

        public string name {get; set;}

    }
}
