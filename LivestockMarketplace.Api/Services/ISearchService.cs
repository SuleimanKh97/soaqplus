using LivestockMarketplace.Api.DTOs;
using LivestockMarketplace.Api.Models;

namespace LivestockMarketplace.Api.Services
{
    public interface ISearchService
    {
        // Product Search
        Task<PagedResultDto<ProductDto>> SearchProductsAsync(ProductSearchDto searchCriteria);
        Task<List<string>> GetProductSuggestionsAsync(string query, int limit = 10);
        Task<ProductSearchFiltersDto> GetAvailableFiltersAsync();

        // Auction Search
        Task<PagedResultDto<AuctionDto>> SearchAuctionsAsync(AuctionSearchDto searchCriteria);
        
        // User Search
        Task<PagedResultDto<UserDto>> SearchUsersAsync(UserSearchDto searchCriteria);

        // Advanced Search
        Task<SearchResultsDto> AdvancedSearchAsync(AdvancedSearchDto searchCriteria);

        // Popular/Trending
        Task<List<ProductDto>> GetTrendingProductsAsync(int limit = 10);
        Task<List<ProductDto>> GetRecentProductsAsync(int limit = 10);
        Task<List<string>> GetPopularSearchTermsAsync(int limit = 10);

        // Search Analytics
        Task LogSearchQueryAsync(string query, string? filters, int userId);
        Task<List<SearchAnalyticsDto>> GetSearchAnalyticsAsync(int days = 30);
    }
}