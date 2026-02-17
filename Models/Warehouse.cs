using System.ComponentModel.DataAnnotations;

namespace WarehouseManagementSystem.Models
{
    public class Warehouse
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        [StringLength(200)]
        public string Location { get; set; }

        [StringLength(20)]
        public string Phone { get; set; }

        [EmailAddress]
        public string Email { get; set; }

        public virtual ICollection<Inventory> Inventories { get; set; }
        public virtual ICollection<StockMovement> StockMovements { get; set; }
    }
}