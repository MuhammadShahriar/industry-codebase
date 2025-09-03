// Core/Models/Product.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StoreHouseAI.Core.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; } // Primary Key

        [Required]
        [MaxLength(50)]
        public string Code { get; set; } = null!; // SKU / unique

        [Required]
        [MaxLength(150)]
        public string Name { get; set; } = null!;

        [MaxLength(500)]
        public string? Description { get; set; }

        [MaxLength(100)]
        public string? Barcode { get; set; }

        [Required]
        [MaxLength(20)]
        public string UnitOfMeasure { get; set; } = "Pc";

        [Range(0, 9999999999999.99)]
        [DataType(DataType.Currency)]
        public decimal CostPrice { get; set; }

        [Range(0, 9999999999999.99)]
        [DataType(DataType.Currency)]
        public decimal SellingPrice { get; set; }

        [Range(0, int.MaxValue)]
        public int? ReorderLevel { get; set; }

        [Range(0, int.MaxValue)]
        public int? ReorderQty { get; set; }

        public bool IsActive { get; set; } = true;

        [MaxLength(100)]
        public string? Category { get; set; }

        [MaxLength(100)]
        public string? Brand { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Computed properties
        [NotMapped]
        public bool IsLowStock => ReorderQty <= ReorderLevel;

        [NotMapped]
        public string StockStatus => IsLowStock ? "Low Stock" : "In Stock";

    }
}
