using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace GlowUp.Models
{
    public class Favorite
    {
        public int Id { get; set; }

        [Required, StringLength(450)] public string UserId { get; set; } = "";

        public int ProductId { get; set; }
        [ValidateNever] public Product? Product { get; set; }

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    }
}