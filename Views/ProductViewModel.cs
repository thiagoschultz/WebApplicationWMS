using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace WarehouseManagementSystem.ViewModels
{
    public class IInventoryService
    {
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
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0")]
        public decimal Price { get; set; }

        [Required]
        [Display(Name = "Category")]
        public int CategoryId { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        [Display(Name = "Minimum Stock")]
        public int MinimumStock { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        [Display(Name = "Maximum Stock")]
        public int MaximumStock { get; set; }

        public SelectList Categories { get; set; }
    }
}