using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WarehouseManagementSystem.Data;

namespace WarehouseManagementSystem.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        [Required]
        [StringLength(50)]
        public string SKU { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        public int CategoryId { get; set; }
        public virtual ApplicationDbContext Category { get; set; }

        public int MinimumStock { get; set; }
        public int MaximumStock { get; set; }

        public virtual ICollection<Inventory> Inventories { get; set; }
        public virtual ICollection<StockMovement> StockMovements { get; set; }
    }
}