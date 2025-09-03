// Service/DTOs/ProductDto.cs
using System.ComponentModel.DataAnnotations;

namespace StoreHouseAI.Core.DTOs
{
    public class ProductDto
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "Product name is required")]
        [StringLength(200, ErrorMessage = "Product name cannot exceed 200 characters")]
        public string Name { get; set; } = string.Empty;
        
        [StringLength(50, ErrorMessage = "SKU cannot exceed 50 characters")]
        public string SKU { get; set; } = string.Empty;
        
        [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters")]
        public string? Description { get; set; }
        
        [Required(ErrorMessage = "Category is required")]
        public int CategoryId { get; set; }
        
        [Required(ErrorMessage = "Quantity is required")]
        [Range(0, int.MaxValue, ErrorMessage = "Quantity must be non-negative")]
        public int Quantity { get; set; }
        
        [Required(ErrorMessage = "Unit is required")]
        [StringLength(50, ErrorMessage = "Unit cannot exceed 50 characters")]
        public string Unit { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Price is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0")]
        public decimal Price { get; set; }
        
        [StringLength(100, ErrorMessage = "Variant cannot exceed 100 characters")]
        public string? Variant { get; set; }
        
        [Range(0, int.MaxValue, ErrorMessage = "Reorder level must be non-negative")]
        public int ReorderLevel { get; set; }
        
        public bool IsActive { get; set; } = true;
        
        // Navigation properties
        public string CategoryName { get; set; } = string.Empty;
        
        // Computed properties
        public bool IsLowStock => Quantity <= ReorderLevel;
        public string StockStatus => IsLowStock ? "Low Stock" : "In Stock";
    }
}
