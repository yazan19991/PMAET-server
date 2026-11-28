using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PMAET_server.Models
{
    public class InventoryProduct
    {
        [Key]
        public int Id { get; set; }

        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;

        public int InventoryId { get; set; }
        public Inventory Inventory { get; set; } = null!;

        public int HouseholdId { get; set; }

        public int MinimumQuantity { get; set; }

    }
}
