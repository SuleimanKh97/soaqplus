using System.ComponentModel.DataAnnotations;

namespace LivestockMarketplace.Api.Models
{
    public class ProductImage
    {
        public int Id { get; set; }
        
        [Required]
        public string ImageUrl { get; set; } = string.Empty;
        
        [StringLength(255)]
        public string? AltText { get; set; }
        
        public int DisplayOrder { get; set; } = 0;
        
        public bool IsPrimary { get; set; } = false;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        // Foreign Key
        public int ProductId { get; set; }
        
        // Navigation Property
        public virtual Product Product { get; set; } = null!;
    }
}