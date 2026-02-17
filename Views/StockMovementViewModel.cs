using System.ComponentModel.DataAnnotations;
using WarehouseManagementSystem.Models;

namespace WarehouseManagementSystem.ViewModels
{
    public class StockMovementViewModel
    {
        public int Id { get; set; }

        [Required]
        public int ProductId { get; set; }
        public string ProductName { get; set; }

        [Required]
        public int WarehouseId { get; set; }
        public string WarehouseName { get; set; }

        [Required]
        public MovementType Type { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be greater than 0")]
        public int Quantity { get; set; }

        [StringLength(200)]
        public string Reference { get; set; }

        [StringLength(500)]
        public string Notes { get; set; }
    }
}