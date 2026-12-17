using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace GlowUp.Models
{
    public class Product
    {
        public int Id { get; set; }
        [Required, StringLength(200)] public string Name { get; set; } = "";
        [Required, StringLength(100)] public string Category { get; set; } = "";
        [Range(typeof(decimal), "0.01", "999999.99")] public decimal Price { get; set; }
        [Required, StringLength(2000)] public string Description { get; set; } = "";
        [Range(0, 1000000)] public int StockQuantity { get; set; }
        [StringLength(300)] public string? ImageUrl { get; set; }
        [StringLength(1000)] public string? HowToUse { get; set; }
        [ValidateNever] public List<Review> Reviews { get; set; } = new();
    }
}
