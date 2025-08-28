using LivestockMarketplace.Api.DTOs;
using LivestockMarketplace.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LivestockMarketplace.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SearchController : ControllerBase
    {
        private readonly ISearchService _searchService;
        private readonly ILogger<SearchController> _logger;

        public SearchController(ISearchService searchService, ILogger<SearchController> logger)
        {
            _searchService = searchService;
            _logger = logger;
        }

        [HttpGet("products")]
        public async Task<ActionResult<PagedResultDto<ProductDto>>> SearchProducts(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? query = null,
            [FromQuery] int? categoryId = null,
            [FromQuery] decimal? minPrice = null,
            [FromQuery] decimal? maxPrice = null,
            [FromQuery] int? minAge = null,
            [FromQuery] int? maxAge = null,
            [FromQuery] string? gender = null,
            [FromQuery] string? breed = null,
            [FromQuery] string? location = null,
            [FromQuery] string? healthStatus = null,
            [FromQuery] string? sortBy = null,
            [FromQuery] string? sortOrder = null,
            [FromQuery] bool? hasImages = null,
            [FromQuery] bool? hasVideos = null,
            [FromQuery] DateTime? createdAfter = null,
            [FromQuery] DateTime? createdBefore = null)
        {
            try
            {
                var searchCriteria = new ProductSearchDto
                {
                    Query = query,
                    CategoryId = categoryId,
                    MinPrice = minPrice,
                    MaxPrice = maxPrice,
                    MinAge = minAge,
                    MaxAge = maxAge,
                    Gender = gender,
                    Breed = breed,
                    Location = location,
                    HealthStatus = healthStatus,
                    SortBy = sortBy,
                    SortOrder = sortOrder,
                    Page = page,
                    PageSize = Math.Min(pageSize, 50), // Limit page size
                    HasImages = hasImages,
                    HasVideos = hasVideos,
                    CreatedAfter = createdAfter,
                    CreatedBefore = createdBefore
                };

                var results = await _searchService.SearchProductsAsync(searchCriteria);
                return Ok(results);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching products");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost("products")]
        public async Task<ActionResult<PagedResultDto<ProductDto>>> SearchProductsAdvanced([FromBody] ProductSearchDto searchCriteria)
        {
            try
            {
                // Validate and limit page size
                searchCriteria.PageSize = Math.Min(searchCriteria.PageSize, 50);
                if (searchCriteria.Page < 1) searchCriteria.Page = 1;

                var results = await _searchService.SearchProductsAsync(searchCriteria);
                return Ok(results);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error performing advanced product search");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("auctions")]
        public async Task<ActionResult<PagedResultDto<AuctionDto>>> SearchAuctions(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? query = null,
            [FromQuery] int? categoryId = null,
            [FromQuery] decimal? minStartingPrice = null,
            [FromQuery] decimal? maxStartingPrice = null,
            [FromQuery] decimal? minCurrentBid = null,
            [FromQuery] decimal? maxCurrentBid = null,
            [FromQuery] string? status = null,
            [FromQuery] DateTime? startTimeAfter = null,
            [FromQuery] DateTime? startTimeBefore = null,
            [FromQuery] DateTime? endTimeAfter = null,
            [FromQuery] DateTime? endTimeBefore = null,
            [FromQuery] string? sortBy = null,
            [FromQuery] string? sortOrder = null,
            [FromQuery] bool? hasReservePrice = null,
            [FromQuery] bool? isApproved = null)
        {
            try
            {
                var searchCriteria = new AuctionSearchDto
                {
                    Query = query,
                    CategoryId = categoryId,
                    MinStartingPrice = minStartingPrice,
                    MaxStartingPrice = maxStartingPrice,
                    MinCurrentBid = minCurrentBid,
                    MaxCurrentBid = maxCurrentBid,
                    Status = status,
                    StartTimeAfter = startTimeAfter,
                    StartTimeBefore = startTimeBefore,
                    EndTimeAfter = endTimeAfter,
                    EndTimeBefore = endTimeBefore,
                    SortBy = sortBy,
                    SortOrder = sortOrder,
                    Page = page,
                    PageSize = Math.Min(pageSize, 50),
                    HasReservePrice = hasReservePrice,
                    IsApproved = isApproved
                };

                var results = await _searchService.SearchAuctionsAsync(searchCriteria);
                return Ok(results);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching auctions");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost("auctions")]
        public async Task<ActionResult<PagedResultDto<AuctionDto>>> SearchAuctionsAdvanced([FromBody] AuctionSearchDto searchCriteria)
        {
            try
            {
                searchCriteria.PageSize = Math.Min(searchCriteria.PageSize, 50);
                if (searchCriteria.Page < 1) searchCriteria.Page = 1;

                var results = await _searchService.SearchAuctionsAsync(searchCriteria);
                return Ok(results);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error performing advanced auction search");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("users")]
        [Authorize] // Only authenticated users can search for other users
        public async Task<ActionResult<PagedResultDto<UserDto>>> SearchUsers(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? query = null,
            [FromQuery] string? role = null,
            [FromQuery] string? location = null,
            [FromQuery] bool? isActive = null,
            [FromQuery] DateTime? joinedAfter = null,
            [FromQuery] DateTime? joinedBefore = null,
            [FromQuery] string? sortBy = null,
            [FromQuery] string? sortOrder = null)
        {
            try
            {
                var searchCriteria = new UserSearchDto
                {
                    Query = query,
                    Role = role,
                    Location = location,
                    IsActive = isActive,
                    JoinedAfter = joinedAfter,
                    JoinedBefore = joinedBefore,
                    SortBy = sortBy,
                    SortOrder = sortOrder,
                    Page = page,
                    PageSize = Math.Min(pageSize, 50)
                };

                var results = await _searchService.SearchUsersAsync(searchCriteria);
                return Ok(results);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching users");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost("advanced")]
        public async Task<ActionResult<SearchResultsDto>> AdvancedSearch([FromBody] AdvancedSearchDto searchCriteria)
        {
            try
            {
                // Validate page sizes
                if (searchCriteria.Products != null)
                {
                    searchCriteria.Products.PageSize = Math.Min(searchCriteria.Products.PageSize, 50);
                    if (searchCriteria.Products.Page < 1) searchCriteria.Products.Page = 1;
                }
                if (searchCriteria.Auctions != null)
                {
                    searchCriteria.Auctions.PageSize = Math.Min(searchCriteria.Auctions.PageSize, 50);
                    if (searchCriteria.Auctions.Page < 1) searchCriteria.Auctions.Page = 1;
                }
                if (searchCriteria.Users != null)
                {
                    searchCriteria.Users.PageSize = Math.Min(searchCriteria.Users.PageSize, 50);
                    if (searchCriteria.Users.Page < 1) searchCriteria.Users.Page = 1;
                }

                var results = await _searchService.AdvancedSearchAsync(searchCriteria);
                return Ok(results);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error performing advanced search");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("suggestions")]
        public async Task<ActionResult<List<string>>> GetSuggestions(
            [FromQuery] string query,
            [FromQuery] int limit = 10)
        {
            try
            {
                if (string.IsNullOrEmpty(query) || query.Length < 2)
                {
                    return Ok(new List<string>());
                }

                limit = Math.Min(limit, 20); // Limit suggestions
                var suggestions = await _searchService.GetProductSuggestionsAsync(query, limit);
                return Ok(suggestions);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting search suggestions for query: {Query}", query);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("filters")]
        public async Task<ActionResult<ProductSearchFiltersDto>> GetAvailableFilters()
        {
            try
            {
                var filters = await _searchService.GetAvailableFiltersAsync();
                return Ok(filters);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting available search filters");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("trending")]
        public async Task<ActionResult<List<ProductDto>>> GetTrendingProducts([FromQuery] int limit = 10)
        {
            try
            {
                limit = Math.Min(limit, 20);
                var products = await _searchService.GetTrendingProductsAsync(limit);
                return Ok(products);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting trending products");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("recent")]
        public async Task<ActionResult<List<ProductDto>>> GetRecentProducts([FromQuery] int limit = 10)
        {
            try
            {
                limit = Math.Min(limit, 20);
                var products = await _searchService.GetRecentProductsAsync(limit);
                return Ok(products);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting recent products");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("popular-terms")]
        public async Task<ActionResult<List<string>>> GetPopularSearchTerms([FromQuery] int limit = 10)
        {
            try
            {
                limit = Math.Min(limit, 20);
                var terms = await _searchService.GetPopularSearchTermsAsync(limit);
                return Ok(terms);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting popular search terms");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("analytics")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<List<SearchAnalyticsDto>>> GetSearchAnalytics([FromQuery] int days = 30)
        {
            try
            {
                days = Math.Min(days, 365); // Limit to 1 year
                var analytics = await _searchService.GetSearchAnalyticsAsync(days);
                return Ok(analytics);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting search analytics");
                return StatusCode(500, "Internal server error");
            }
        }
    }
}