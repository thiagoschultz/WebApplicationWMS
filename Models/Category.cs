using System.ComponentModel.DataAnnotations;

namespace WarehouseManagementSystem.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [StringLength(250)]
        public string Description { get; set; }

        public virtual ICollection<Product> Products { get; set; }
    }
}