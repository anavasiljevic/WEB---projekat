using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace GlowUp.Models
{
    public class Review
    {
        public int Id { get; set; }

        public int ProductId { get; set; }
        [ValidateNever] public Product? Product { get; set; }

        [Required, StringLength(450)] public string UserId { get; set; } = "";
        [Required, StringLength(256)] public string UserName { get; set; } = "";

        [Range(1, 5)] public int Rating { get; set; }
        [Required, StringLength(1000)] public string Comment { get; set; } = "";

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    }
}
