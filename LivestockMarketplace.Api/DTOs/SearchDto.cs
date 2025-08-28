using System.ComponentModel.DataAnnotations;

namespace LivestockMarketplace.Api.DTOs
{
    public class ProductSearchDto
    {
        public string? Query { get; set; }
        public int? CategoryId { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public int? MinAge { get; set; }
        public int? MaxAge { get; set; }
        public string? Gender { get; set; }
        public string? Breed { get; set; }
        public string? Location { get; set; }
        public string? HealthStatus { get; set; }
        public string? SortBy { get; set; } = "CreatedAt"; // CreatedAt, Price, Title, Age
        public string? SortOrder { get; set; } = "desc"; // asc, desc
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public bool? HasImages { get; set; }
        public bool? HasVideos { get; set; }
        public DateTime? CreatedAfter { get; set; }
        public DateTime? CreatedBefore { get; set; }
    }

    public class AuctionSearchDto
    {
        public string? Query { get; set; }
        public int? CategoryId { get; set; }
        public decimal? MinStartingPrice { get; set; }
        public decimal? MaxStartingPrice { get; set; }
        public decimal? MinCurrentBid { get; set; }
        public decimal? MaxCurrentBid { get; set; }
        public string? Status { get; set; }
        public DateTime? StartTimeAfter { get; set; }
        public DateTime? StartTimeBefore { get; set; }
        public DateTime? EndTimeAfter { get; set; }
        public DateTime? EndTimeBefore { get; set; }
        public string? SortBy { get; set; } = "StartTime";
        public string? SortOrder { get; set; } = "asc";
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public bool? HasReservePrice { get; set; }
        public bool? IsApproved { get; set; }
    }

    public class UserSearchDto
    {
        public string? Query { get; set; }
        public string? Role { get; set; }
        public string? Location { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? JoinedAfter { get; set; }
        public DateTime? JoinedBefore { get; set; }
        public string? SortBy { get; set; } = "CreatedAt";
        public string? SortOrder { get; set; } = "desc";
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }

    public class AdvancedSearchDto
    {
        public string? GlobalQuery { get; set; }
        public ProductSearchDto? Products { get; set; }
        public AuctionSearchDto? Auctions { get; set; }
        public UserSearchDto? Users { get; set; }
        public bool SearchProducts { get; set; } = true;
        public bool SearchAuctions { get; set; } = true;
        public bool SearchUsers { get; set; } = false;
    }

    public class SearchResultsDto
    {
        public PagedResultDto<ProductDto> Products { get; set; } = new();
        public PagedResultDto<AuctionDto> Auctions { get; set; } = new();
        public PagedResultDto<UserDto> Users { get; set; } = new();
        public int TotalResults { get; set; }
        public double SearchDurationMs { get; set; }
    }

    public class ProductSearchFiltersDto
    {
        public List<CategoryFilterDto> Categories { get; set; } = new();
        public List<string> Breeds { get; set; } = new();
        public List<string> Locations { get; set; } = new();
        public List<string> HealthStatuses { get; set; } = new();
        public PriceRangeDto PriceRange { get; set; } = new();
        public AgeRangeDto AgeRange { get; set; } = new();
    }

    public class CategoryFilterDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int ProductCount { get; set; }
    }

    public class PriceRangeDto
    {
        public decimal MinPrice { get; set; }
        public decimal MaxPrice { get; set; }
    }

    public class AgeRangeDto
    {
        public int MinAge { get; set; }
        public int MaxAge { get; set; }
    }

    public class SearchAnalyticsDto
    {
        public string Query { get; set; } = string.Empty;
        public int SearchCount { get; set; }
        public DateTime Date { get; set; }
        public int ResultCount { get; set; }
        public double AverageResponseTime { get; set; }
    }

    public class SearchSuggestionDto
    {
        public string Suggestion { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty; // Product, Breed, Category, etc.
        public int Relevance { get; set; }
    }
}