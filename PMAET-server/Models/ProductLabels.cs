using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PMAET_server.Models
{
    public class ProductLabel
    {
        public int HouseholdId { get; set; }
        public Household Household { get; set; } = null!;

        public int ProductId { get; set; }
        [ForeignKey(nameof(HouseholdId) + "," + nameof(ProductId))]
        public Product Product { get; set; } = null!;

        public int LabelId { get; set; }
        [ForeignKey(nameof(HouseholdId) + "," + nameof(LabelId))]
        public lable Label { get; set; } = null!;

        public int AssignedByUserId { get; set; }
        public User AssignedByUser { get; set; } = null!;
    }
}