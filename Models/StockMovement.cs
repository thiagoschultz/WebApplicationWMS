using System.ComponentModel.DataAnnotations;

namespace WarehouseManagementSystem.Models
{
    public class StockMovement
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
        public MovementType Type { get; set; }

        [Required]
        public int Quantity { get; set; }

        public DateTime MovementDate { get; set; }

        [StringLength(200)]
        public string Reference { get; set; }

        [StringLength(500)]
        public string Notes { get; set; }

        public string UserId { get; set; }
    }

    public enum MovementType
    {
        Receive = 1,
        Ship = 2,
        Transfer = 3,
        Adjustment = 4
    }
}