using System.ComponentModel.DataAnnotations;

namespace LivestockMarketplace.Api.Models
{
    public class ProductVideo
    {
        public int Id { get; set; }
        
        [Required]
        public string VideoUrl { get; set; } = string.Empty;
        
        [StringLength(255)]
        public string? Title { get; set; }
        
        public string? ThumbnailUrl { get; set; }
        
        public int Duration { get; set; } = 0; // in seconds
        
        public int DisplayOrder { get; set; } = 0;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        // Foreign Key
        public int ProductId { get; set; }
        
        // Navigation Property
        public virtual Product Product { get; set; } = null!;
    }
}