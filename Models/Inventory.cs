using System.ComponentModel.DataAnnotations;

namespace WarehouseManagementSystem.Models
{
    public class Inventory
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ProductId { get; set; }
        public virtual Product Product { get; set; }

        [Required]
        public int WarehouseId { get; set; }
        public virtual Warehouse Warehouse { get; set; }

        [Required]
        public int Quantity { get; set; }

        [StringLength(50)]
        public string BinLocation { get; set; }

        public DateTime LastUpdated { get; set; }
    }
}