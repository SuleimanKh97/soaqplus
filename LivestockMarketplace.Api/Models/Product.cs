using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LivestockMarketplace.Api.Models
{
    public class Product
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;
        
        [Required]
        public string Description { get; set; } = string.Empty;
        
        [Required]
        public int CategoryId { get; set; }
        
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }
        
        [StringLength(50)]
        public string? Breed { get; set; }
        
        public int? Age { get; set; } // in months
        
        [StringLength(10)]
        public string? Gender { get; set; } // Male, Female
        
        [Column(TypeName = "decimal(8,2)")]
        public decimal? Weight { get; set; } // in kg
        
        public string? HealthStatus { get; set; }
        
        public string? VaccinationRecord { get; set; }
        
        public string? Location { get; set; }
        
        public bool IsAvailable { get; set; } = true;
        
        public bool IsApproved { get; set; } = false;
        
        public ProductStatus Status { get; set; } = ProductStatus.Pending;
        
        public string? AdminNotes { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime? UpdatedAt { get; set; }
        
        // Foreign Keys
        public int SellerId { get; set; }
        
        // Navigation Properties
        public virtual User Seller { get; set; } = null!;
        public virtual Category Category { get; set; } = null!;
        public virtual ICollection<ProductImage> Images { get; set; } = new List<ProductImage>();
        public virtual ICollection<ProductVideo> Videos { get; set; } = new List<ProductVideo>();
        public virtual Auction? Auction { get; set; }
    }
    
    public enum ProductStatus
    {
        Pending = 0,
        Approved = 1,
        Rejected = 2,
        Sold = 3,
        Inactive = 4
    }
}