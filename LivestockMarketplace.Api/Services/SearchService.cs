using AutoMapper;
using LivestockMarketplace.Api.Data;
using LivestockMarketplace.Api.DTOs;
using LivestockMarketplace.Api.Models;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace LivestockMarketplace.Api.Services
{
    public class SearchService : ISearchService
    {
        private readonly LivestockMarketplaceContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<SearchService> _logger;

        public SearchService(LivestockMarketplaceContext context, IMapper mapper, ILogger<SearchService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<PagedResultDto<ProductDto>> SearchProductsAsync(ProductSearchDto searchCriteria)
        {
            var stopwatch = Stopwatch.StartNew();

            try
            {
                var query = _context.Products
                    .Include(p => p.Seller)
                    .Include(p => p.Category)
                    .Include(p => p.Images)
                    .Include(p => p.Videos)
                    .Where(p => p.Status == ProductStatus.Approved);

                // Text search
                if (!string.IsNullOrEmpty(searchCriteria.Query))
                {
                    var searchTerm = searchCriteria.Query.ToLower();
                    query = query.Where(p => 
                        p.Title.ToLower().Contains(searchTerm) ||
                        p.Description.ToLower().Contains(searchTerm) ||
                        p.Breed.ToLower().Contains(searchTerm) ||
                        p.Category.Name.ToLower().Contains(searchTerm));
                }

                // Category filter
                if (searchCriteria.CategoryId.HasValue)
                {
                    query = query.Where(p => p.CategoryId == searchCriteria.CategoryId.Value);
                }

                // Price range filter
                if (searchCriteria.MinPrice.HasValue)
                {
                    query = query.Where(p => p.Price >= searchCriteria.MinPrice.Value);
                }
                if (searchCriteria.MaxPrice.HasValue)
                {
                    query = query.Where(p => p.Price <= searchCriteria.MaxPrice.Value);
                }

                // Age range filter
                if (searchCriteria.MinAge.HasValue)
                {
                    query = query.Where(p => p.Age >= searchCriteria.MinAge.Value);
                }
                if (searchCriteria.MaxAge.HasValue)
                {
                    query = query.Where(p => p.Age <= searchCriteria.MaxAge.Value);
                }

                // Gender filter
                if (!string.IsNullOrEmpty(searchCriteria.Gender))
                {
                    query = query.Where(p => p.Gender.ToLower() == searchCriteria.Gender.ToLower());
                }

                // Breed filter
                if (!string.IsNullOrEmpty(searchCriteria.Breed))
                {
                    query = query.Where(p => p.Breed.ToLower().Contains(searchCriteria.Breed.ToLower()));
                }

                // Location filter
                if (!string.IsNullOrEmpty(searchCriteria.Location))
                {
                    query = query.Where(p => p.Location.ToLower().Contains(searchCriteria.Location.ToLower()));
                }

                // Health status filter
                if (!string.IsNullOrEmpty(searchCriteria.HealthStatus))
                {
                    query = query.Where(p => p.HealthStatus.ToLower() == searchCriteria.HealthStatus.ToLower());
                }

                // Media filters
                if (searchCriteria.HasImages.HasValue && searchCriteria.HasImages.Value)
                {
                    query = query.Where(p => p.Images.Any());
                }
                if (searchCriteria.HasVideos.HasValue && searchCriteria.HasVideos.Value)
                {
                    query = query.Where(p => p.Videos.Any());
                }

                // Date range filters
                if (searchCriteria.CreatedAfter.HasValue)
                {
                    query = query.Where(p => p.CreatedAt >= searchCriteria.CreatedAfter.Value);
                }
                if (searchCriteria.CreatedBefore.HasValue)
                {
                    query = query.Where(p => p.CreatedAt <= searchCriteria.CreatedBefore.Value);
                }

                // Sorting
                query = ApplyProductSorting(query, searchCriteria.SortBy, searchCriteria.SortOrder);

                var totalCount = await query.CountAsync();
                var products = await query
                    .Skip((searchCriteria.Page - 1) * searchCriteria.PageSize)
                    .Take(searchCriteria.PageSize)
                    .ToListAsync();

                stopwatch.Stop();

                // Log search query for analytics
                if (!string.IsNullOrEmpty(searchCriteria.Query))
                {
                    _ = Task.Run(async () => 
                    {
                        try
                        {
                            await LogSearchQueryAsync(searchCriteria.Query, 
                                $"Category:{searchCriteria.CategoryId},Price:{searchCriteria.MinPrice}-{searchCriteria.MaxPrice}", 
                                0); // Anonymous search for now
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "Error logging search query");
                        }
                    });
                }

                return new PagedResultDto<ProductDto>
                {
                    Items = _mapper.Map<List<ProductDto>>(products),
                    TotalCount = totalCount,
                    Page = searchCriteria.Page,
                    PageSize = searchCriteria.PageSize
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching products with criteria: {@SearchCriteria}", searchCriteria);
                throw;
            }
        }

        public async Task<PagedResultDto<AuctionDto>> SearchAuctionsAsync(AuctionSearchDto searchCriteria)
        {
            try
            {
                var query = _context.Auctions
                    .Include(a => a.Product)
                    .ThenInclude(p => p.Seller)
                    .Include(a => a.Product.Category)
                    .Include(a => a.Product.Images)
                    .Include(a => a.Bids)
                    .ThenInclude(b => b.Bidder)
                    .Where(a => a.IsApproved);

                // Text search
                if (!string.IsNullOrEmpty(searchCriteria.Query))
                {
                    var searchTerm = searchCriteria.Query.ToLower();
                    query = query.Where(a => 
                        a.Title.ToLower().Contains(searchTerm) ||
                        a.Description.ToLower().Contains(searchTerm) ||
                        a.Product.Title.ToLower().Contains(searchTerm) ||
                        a.Product.Breed.ToLower().Contains(searchTerm));
                }

                // Category filter
                if (searchCriteria.CategoryId.HasValue)
                {
                    query = query.Where(a => a.Product.CategoryId == searchCriteria.CategoryId.Value);
                }

                // Starting price range
                if (searchCriteria.MinStartingPrice.HasValue)
                {
                    query = query.Where(a => a.StartingPrice >= searchCriteria.MinStartingPrice.Value);
                }
                if (searchCriteria.MaxStartingPrice.HasValue)
                {
                    query = query.Where(a => a.StartingPrice <= searchCriteria.MaxStartingPrice.Value);
                }

                // Current bid range
                if (searchCriteria.MinCurrentBid.HasValue || searchCriteria.MaxCurrentBid.HasValue)
                {
                    var auctionsWithBids = query.Where(a => a.Bids.Any());
                    
                    if (searchCriteria.MinCurrentBid.HasValue)
                    {
                        auctionsWithBids = auctionsWithBids.Where(a => 
                            a.Bids.Max(b => b.Amount) >= searchCriteria.MinCurrentBid.Value);
                    }
                    if (searchCriteria.MaxCurrentBid.HasValue)
                    {
                        auctionsWithBids = auctionsWithBids.Where(a => 
                            a.Bids.Max(b => b.Amount) <= searchCriteria.MaxCurrentBid.Value);
                    }
                    
                    query = auctionsWithBids;
                }

                // Status filter
                if (!string.IsNullOrEmpty(searchCriteria.Status) && 
                    Enum.TryParse<AuctionStatus>(searchCriteria.Status, out var status))
                {
                    query = query.Where(a => a.Status == status);
                }

                // Time filters
                if (searchCriteria.StartTimeAfter.HasValue)
                {
                    query = query.Where(a => a.StartTime >= searchCriteria.StartTimeAfter.Value);
                }
                if (searchCriteria.StartTimeBefore.HasValue)
                {
                    query = query.Where(a => a.StartTime <= searchCriteria.StartTimeBefore.Value);
                }
                if (searchCriteria.EndTimeAfter.HasValue)
                {
                    query = query.Where(a => a.EndTime >= searchCriteria.EndTimeAfter.Value);
                }
                if (searchCriteria.EndTimeBefore.HasValue)
                {
                    query = query.Where(a => a.EndTime <= searchCriteria.EndTimeBefore.Value);
                }

                // Reserve price filter
                if (searchCriteria.HasReservePrice.HasValue)
                {
                    query = searchCriteria.HasReservePrice.Value
                        ? query.Where(a => a.ReservePrice.HasValue)
                        : query.Where(a => !a.ReservePrice.HasValue);
                }

                // Approved filter
                if (searchCriteria.IsApproved.HasValue)
                {
                    query = query.Where(a => a.IsApproved == searchCriteria.IsApproved.Value);
                }

                // Sorting
                query = ApplyAuctionSorting(query, searchCriteria.SortBy, searchCriteria.SortOrder);

                var totalCount = await query.CountAsync();
                var auctions = await query
                    .Skip((searchCriteria.Page - 1) * searchCriteria.PageSize)
                    .Take(searchCriteria.PageSize)
                    .ToListAsync();

                return new PagedResultDto<AuctionDto>
                {
                    Items = _mapper.Map<List<AuctionDto>>(auctions),
                    TotalCount = totalCount,
                    Page = searchCriteria.Page,
                    PageSize = searchCriteria.PageSize
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching auctions with criteria: {@SearchCriteria}", searchCriteria);
                throw;
            }
        }

        public async Task<PagedResultDto<UserDto>> SearchUsersAsync(UserSearchDto searchCriteria)
        {
            try
            {
                var query = _context.Users.AsQueryable();

                // Text search
                if (!string.IsNullOrEmpty(searchCriteria.Query))
                {
                    var searchTerm = searchCriteria.Query.ToLower();
                    query = query.Where(u => 
                        u.Username.ToLower().Contains(searchTerm) ||
                        u.FirstName.ToLower().Contains(searchTerm) ||
                        u.LastName.ToLower().Contains(searchTerm) ||
                        u.Email.ToLower().Contains(searchTerm));
                }

                // Role filter
                if (!string.IsNullOrEmpty(searchCriteria.Role))
                {
                    if (Enum.TryParse<UserRole>(searchCriteria.Role, true, out var userRole))
                    {
                        query = query.Where(u => u.Role == userRole);
                    }
                }

                // Location filter - using Address since Location doesn't exist on User
                if (!string.IsNullOrEmpty(searchCriteria.Location))
                {
                    query = query.Where(u => u.Address != null && u.Address.ToLower().Contains(searchCriteria.Location.ToLower()));
                }

                // Active status filter
                if (searchCriteria.IsActive.HasValue)
                {
                    query = query.Where(u => u.IsActive == searchCriteria.IsActive.Value);
                }

                // Date filters
                if (searchCriteria.JoinedAfter.HasValue)
                {
                    query = query.Where(u => u.CreatedAt >= searchCriteria.JoinedAfter.Value);
                }
                if (searchCriteria.JoinedBefore.HasValue)
                {
                    query = query.Where(u => u.CreatedAt <= searchCriteria.JoinedBefore.Value);
                }

                // Sorting
                query = ApplyUserSorting(query, searchCriteria.SortBy, searchCriteria.SortOrder);

                var totalCount = await query.CountAsync();
                var users = await query
                    .Skip((searchCriteria.Page - 1) * searchCriteria.PageSize)
                    .Take(searchCriteria.PageSize)
                    .ToListAsync();

                return new PagedResultDto<UserDto>
                {
                    Items = _mapper.Map<List<UserDto>>(users),
                    TotalCount = totalCount,
                    Page = searchCriteria.Page,
                    PageSize = searchCriteria.PageSize
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching users with criteria: {@SearchCriteria}", searchCriteria);
                throw;
            }
        }

        public async Task<SearchResultsDto> AdvancedSearchAsync(AdvancedSearchDto searchCriteria)
        {
            var stopwatch = Stopwatch.StartNew();
            var results = new SearchResultsDto();

            try
            {
                var tasks = new List<Task>();

                if (searchCriteria.SearchProducts && searchCriteria.Products != null)
                {
                    if (!string.IsNullOrEmpty(searchCriteria.GlobalQuery) && string.IsNullOrEmpty(searchCriteria.Products.Query))
                    {
                        searchCriteria.Products.Query = searchCriteria.GlobalQuery;
                    }
                    tasks.Add(SearchProductsAsync(searchCriteria.Products).ContinueWith(t => results.Products = t.Result));
                }

                if (searchCriteria.SearchAuctions && searchCriteria.Auctions != null)
                {
                    if (!string.IsNullOrEmpty(searchCriteria.GlobalQuery) && string.IsNullOrEmpty(searchCriteria.Auctions.Query))
                    {
                        searchCriteria.Auctions.Query = searchCriteria.GlobalQuery;
                    }
                    tasks.Add(SearchAuctionsAsync(searchCriteria.Auctions).ContinueWith(t => results.Auctions = t.Result));
                }

                if (searchCriteria.SearchUsers && searchCriteria.Users != null)
                {
                    if (!string.IsNullOrEmpty(searchCriteria.GlobalQuery) && string.IsNullOrEmpty(searchCriteria.Users.Query))
                    {
                        searchCriteria.Users.Query = searchCriteria.GlobalQuery;
                    }
                    tasks.Add(SearchUsersAsync(searchCriteria.Users).ContinueWith(t => results.Users = t.Result));
                }

                await Task.WhenAll(tasks);

                results.TotalResults = results.Products.TotalCount + results.Auctions.TotalCount + results.Users.TotalCount;
                stopwatch.Stop();
                results.SearchDurationMs = stopwatch.Elapsed.TotalMilliseconds;

                return results;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error performing advanced search with criteria: {@SearchCriteria}", searchCriteria);
                throw;
            }
        }

        public async Task<List<string>> GetProductSuggestionsAsync(string query, int limit = 10)
        {
            try
            {
                if (string.IsNullOrEmpty(query) || query.Length < 2)
                    return new List<string>();

                var searchTerm = query.ToLower();
                var suggestions = new List<string>();

                // Get product title suggestions
                var titleSuggestions = await _context.Products
                    .Where(p => p.Title.ToLower().Contains(searchTerm) && p.Status == ProductStatus.Approved)
                    .Select(p => p.Title)
                    .Distinct()
                    .Take(limit / 2)
                    .ToListAsync();

                suggestions.AddRange(titleSuggestions);

                // Get breed suggestions
                var breedSuggestions = await _context.Products
                    .Where(p => p.Breed.ToLower().Contains(searchTerm) && p.Status == ProductStatus.Approved)
                    .Select(p => p.Breed)
                    .Distinct()
                    .Take(limit - suggestions.Count)
                    .ToListAsync();

                suggestions.AddRange(breedSuggestions);

                return suggestions.Take(limit).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting product suggestions for query: {Query}", query);
                return new List<string>();
            }
        }

        public async Task<ProductSearchFiltersDto> GetAvailableFiltersAsync()
        {
            try
            {
                var filters = new ProductSearchFiltersDto();

                // Get categories with product counts
                filters.Categories = await _context.Categories
                    .Select(c => new CategoryFilterDto
                    {
                        Id = c.Id,
                        Name = c.Name,
                        ProductCount = c.Products.Count(p => p.Status == ProductStatus.Approved)
                    })
                    .Where(c => c.ProductCount > 0)
                    .ToListAsync();

                // Get unique breeds
                filters.Breeds = await _context.Products
                    .Where(p => p.Status == ProductStatus.Approved && !string.IsNullOrEmpty(p.Breed))
                    .Select(p => p.Breed)
                    .Distinct()
                    .OrderBy(b => b)
                    .ToListAsync();

                // Get unique locations
                filters.Locations = await _context.Products
                    .Where(p => p.Status == ProductStatus.Approved && !string.IsNullOrEmpty(p.Location))
                    .Select(p => p.Location)
                    .Distinct()
                    .OrderBy(l => l)
                    .ToListAsync();

                // Get unique health statuses
                filters.HealthStatuses = await _context.Products
                    .Where(p => p.Status == ProductStatus.Approved && !string.IsNullOrEmpty(p.HealthStatus))
                    .Select(p => p.HealthStatus)
                    .Distinct()
                    .OrderBy(h => h)
                    .ToListAsync();

                // Get price range
                var priceStats = await _context.Products
                    .Where(p => p.Status == ProductStatus.Approved)
                    .GroupBy(p => 1)
                    .Select(g => new { Min = g.Min(p => p.Price), Max = g.Max(p => p.Price) })
                    .FirstOrDefaultAsync();

                if (priceStats != null)
                {
                    filters.PriceRange = new PriceRangeDto
                    {
                        MinPrice = priceStats.Min,
                        MaxPrice = priceStats.Max
                    };
                }

                // Get age range
                var ageStats = await _context.Products
                    .Where(p => p.Status == ProductStatus.Approved)
                    .GroupBy(p => 1)
                    .Select(g => new { Min = g.Min(p => p.Age), Max = g.Max(p => p.Age) })
                    .FirstOrDefaultAsync();

                if (ageStats != null)
                {
                    filters.AgeRange = new AgeRangeDto
                    {
                        MinAge = ageStats.Min ?? 0,
                        MaxAge = ageStats.Max ?? 0
                    };
                }

                return filters;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting available filters");
                throw;
            }
        }

        public async Task<List<ProductDto>> GetTrendingProductsAsync(int limit = 10)
        {
            try
            {
                // Simple trending logic: most recently added products with images
                var products = await _context.Products
                    .Include(p => p.Seller)
                    .Include(p => p.Category)
                    .Include(p => p.Images)
                    .Where(p => p.Status == ProductStatus.Approved && p.Images.Any())
                    .OrderByDescending(p => p.CreatedAt)
                    .Take(limit)
                    .ToListAsync();

                return _mapper.Map<List<ProductDto>>(products);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting trending products");
                return new List<ProductDto>();
            }
        }

        public async Task<List<ProductDto>> GetRecentProductsAsync(int limit = 10)
        {
            try
            {
                var products = await _context.Products
                    .Include(p => p.Seller)
                    .Include(p => p.Category)
                    .Include(p => p.Images)
                    .Where(p => p.Status == ProductStatus.Approved)
                    .OrderByDescending(p => p.CreatedAt)
                    .Take(limit)
                    .ToListAsync();

                return _mapper.Map<List<ProductDto>>(products);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting recent products");
                return new List<ProductDto>();
            }
        }

        public async Task<List<string>> GetPopularSearchTermsAsync(int limit = 10)
        {
            try
            {
                // This would require a search log table in a real implementation
                // For now, return some sample popular terms
                return new List<string>
                {
                    "sheep", "goats", "cattle", "lambs", "breeding", "dairy", "beef", "young", "healthy", "vaccinated"
                }.Take(limit).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting popular search terms");
                return new List<string>();
            }
        }

        public async Task LogSearchQueryAsync(string query, string? filters, int userId)
        {
            try
            {
                // In a real implementation, this would save to a SearchLog table
                _logger.LogInformation("Search logged - Query: {Query}, Filters: {Filters}, UserId: {UserId}", 
                    query, filters, userId);
                await Task.CompletedTask;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error logging search query");
            }
        }

        public async Task<List<SearchAnalyticsDto>> GetSearchAnalyticsAsync(int days = 30)
        {
            try
            {
                // This would analyze actual search logs in a real implementation
                // For now, return sample data
                var analytics = new List<SearchAnalyticsDto>();
                var startDate = DateTime.UtcNow.AddDays(-days);

                for (int i = 0; i < days; i++)
                {
                    analytics.Add(new SearchAnalyticsDto
                    {
                        Date = startDate.AddDays(i),
                        Query = "General Search",
                        SearchCount = Random.Shared.Next(10, 100),
                        ResultCount = Random.Shared.Next(50, 500),
                        AverageResponseTime = Random.Shared.NextDouble() * 1000
                    });
                }

                return analytics;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting search analytics");
                return new List<SearchAnalyticsDto>();
            }
        }

        private IQueryable<Product> ApplyProductSorting(IQueryable<Product> query, string? sortBy, string? sortOrder)
        {
            var isDescending = sortOrder?.ToLower() == "desc";

            return sortBy?.ToLower() switch
            {
                "price" => isDescending ? query.OrderByDescending(p => p.Price) : query.OrderBy(p => p.Price),
                "title" => isDescending ? query.OrderByDescending(p => p.Title) : query.OrderBy(p => p.Title),
                "age" => isDescending ? query.OrderByDescending(p => p.Age) : query.OrderBy(p => p.Age),
                "createdat" or _ => isDescending ? query.OrderByDescending(p => p.CreatedAt) : query.OrderBy(p => p.CreatedAt)
            };
        }

        private IQueryable<Auction> ApplyAuctionSorting(IQueryable<Auction> query, string? sortBy, string? sortOrder)
        {
            var isDescending = sortOrder?.ToLower() == "desc";

            return sortBy?.ToLower() switch
            {
                "startingprice" => isDescending ? query.OrderByDescending(a => a.StartingPrice) : query.OrderBy(a => a.StartingPrice),
                "endtime" => isDescending ? query.OrderByDescending(a => a.EndTime) : query.OrderBy(a => a.EndTime),
                "title" => isDescending ? query.OrderByDescending(a => a.Title) : query.OrderBy(a => a.Title),
                "starttime" or _ => isDescending ? query.OrderByDescending(a => a.StartTime) : query.OrderBy(a => a.StartTime)
            };
        }

        private IQueryable<User> ApplyUserSorting(IQueryable<User> query, string? sortBy, string? sortOrder)
        {
            var isDescending = sortOrder?.ToLower() == "desc";

            return sortBy?.ToLower() switch
            {
                "username" => isDescending ? query.OrderByDescending(u => u.Username) : query.OrderBy(u => u.Username),
                "email" => isDescending ? query.OrderByDescending(u => u.Email) : query.OrderBy(u => u.Email),
                "role" => isDescending ? query.OrderByDescending(u => u.Role) : query.OrderBy(u => u.Role),
                "createdat" or _ => isDescending ? query.OrderByDescending(u => u.CreatedAt) : query.OrderBy(u => u.CreatedAt)
            };
        }
    }
}