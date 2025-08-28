using System.ComponentModel.DataAnnotations;

namespace LivestockMarketplace.Api.DTOs
{
    public class ProductCreateDto
    {
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;
        
        [Required]
        public string Description { get; set; } = string.Empty;
        
        [Required]
        public int CategoryId { get; set; }
        
        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal Price { get; set; }
        
        public string? Breed { get; set; }
        public int? Age { get; set; }
        public string? Gender { get; set; }
        public decimal? Weight { get; set; }
        public string? HealthStatus { get; set; }
        public string? VaccinationRecord { get; set; }
        public string? Location { get; set; }
    }

    public class ProductUpdateDto
    {
        [StringLength(200)]
        public string? Title { get; set; }
        
        public string? Description { get; set; }
        
        public int? CategoryId { get; set; }
        
        [Range(0.01, double.MaxValue)]
        public decimal? Price { get; set; }
        
        public string? Breed { get; set; }
        public int? Age { get; set; }
        public string? Gender { get; set; }
        public decimal? Weight { get; set; }
        public string? HealthStatus { get; set; }
        public string? VaccinationRecord { get; set; }
        public string? Location { get; set; }
        public bool? IsAvailable { get; set; }
    }

    public class ProductDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string? Breed { get; set; }
        public int? Age { get; set; }
        public string? Gender { get; set; }
        public decimal? Weight { get; set; }
        public string? HealthStatus { get; set; }
        public string? VaccinationRecord { get; set; }
        public string? Location { get; set; }
        public bool IsAvailable { get; set; }
        public bool IsApproved { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        
        public CategoryDto Category { get; set; } = null!;
        public UserDto Seller { get; set; } = null!;
        public List<ProductImageDto> Images { get; set; } = new();
        public List<ProductVideoDto> Videos { get; set; } = new();
    }

    public class ProductImageDto
    {
        public int Id { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public string? AltText { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsPrimary { get; set; }
    }

    public class ProductVideoDto
    {
        public int Id { get; set; }
        public string VideoUrl { get; set; } = string.Empty;
        public string? Title { get; set; }
        public string? ThumbnailUrl { get; set; }
        public int Duration { get; set; }
        public int DisplayOrder { get; set; }
    }

    public class CategoryDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }
        public bool IsActive { get; set; }
    }
}