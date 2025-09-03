using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StoreHouseAI.Web.Models
{
    public class ProductViewModel
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        [Display(Name = "Product Code")]
        public string Code { get; set; } = null!;

        [Required]
        [MaxLength(150)]
        [Display(Name = "Product Name")]
        public string Name { get; set; } = null!;

        [MaxLength(500)]
        [Display(Name = "Description")]
        public string? Description { get; set; }

        [MaxLength(100)]
        [Display(Name = "Barcode")]
        public string? Barcode { get; set; }

        [Required]
        [MaxLength(20)]
        [Display(Name = "Unit of Measure")]
        public string UnitOfMeasure { get; set; } = "Pc";

        [Range(0, 9999999999999.99)]
        [DataType(DataType.Currency)]
        [Display(Name = "Cost Price")]
        public decimal CostPrice { get; set; }

        [Range(0, 9999999999999.99)]
        [DataType(DataType.Currency)]
        [Display(Name = "Selling Price")]
        public decimal SellingPrice { get; set; }

        [Range(0, int.MaxValue)]
        [Display(Name = "Reorder Level")]
        public int? ReorderLevel { get; set; }

        [Range(0, int.MaxValue)]
        [Display(Name = "Reorder Quantity")]
        public int? ReorderQty { get; set; }

        [Display(Name = "Active")]
        public bool IsActive { get; set; } = true;

        [MaxLength(100)]
        [Display(Name = "Category")]
        public string? Category { get; set; }

        [MaxLength(100)]
        [Display(Name = "Brand")]
        public string? Brand { get; set; }

        [Display(Name = "Created At")]
        [DataType(DataType.DateTime)]
        public DateTime CreatedAt { get; set; }

        // Computed UI properties
        public bool IsLowStock => ReorderQty.HasValue && ReorderLevel.HasValue && ReorderQty <= ReorderLevel;

        public string StockStatus => IsLowStock ? "Low Stock" : "In Stock";
    }
}
