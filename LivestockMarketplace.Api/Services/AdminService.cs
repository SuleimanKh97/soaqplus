using AutoMapper;
using LivestockMarketplace.Api.Data;
using LivestockMarketplace.Api.DTOs;
using LivestockMarketplace.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace LivestockMarketplace.Api.Services
{
    public class AdminService : IAdminService
    {
        private readonly LivestockMarketplaceContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<AdminService> _logger;

        public AdminService(LivestockMarketplaceContext context, IMapper mapper, ILogger<AdminService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        // User Management
        public async Task<PagedResultDto<UserDto>> GetAllUsersAsync(int page, int pageSize, string? searchTerm, string? role)
        {
            var query = _context.Users.AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(u => u.FirstName.Contains(searchTerm) || 
                                        u.LastName.Contains(searchTerm) || 
                                        u.Email.Contains(searchTerm) ||
                                        u.Username.Contains(searchTerm));
            }

            if (!string.IsNullOrEmpty(role))
            {
                if (Enum.TryParse<UserRole>(role, true, out var userRole))
                {
                    query = query.Where(u => u.Role == userRole);
                }
            }

            var totalCount = await query.CountAsync();
            var users = await query
                .OrderBy(u => u.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResultDto<UserDto>
            {
                Items = _mapper.Map<List<UserDto>>(users),
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<UserDto?> GetUserByIdAsync(int userId)
        {
            var user = await _context.Users.FindAsync(userId);
            return user != null ? _mapper.Map<UserDto>(user) : null;
        }

        public async Task<bool> UpdateUserStatusAsync(int userId, bool isActive)
        {
            try
            {
                var user = await _context.Users.FindAsync(userId);
                if (user == null) return false;

                user.IsActive = isActive;
                user.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating user status for user {UserId}", userId);
                return false;
            }
        }

        public async Task<bool> UpdateUserRoleAsync(int userId, string role)
        {
            try
            {
                var user = await _context.Users.FindAsync(userId);
                if (user == null) return false;

                if (Enum.TryParse<UserRole>(role, true, out var userRole))
                {
                    user.Role = userRole;
                    user.UpdatedAt = DateTime.UtcNow;

                    await _context.SaveChangesAsync();
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating user role for user {UserId}", userId);
                return false;
            }
        }

        public async Task<bool> DeleteUserAsync(int userId)
        {
            try
            {
                var user = await _context.Users.FindAsync(userId);
                if (user == null) return false;

                // Soft delete - just deactivate the user
                user.IsActive = false;
                user.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting user {UserId}", userId);
                return false;
            }
        }

        // Product Management
        public async Task<PagedResultDto<ProductDto>> GetPendingProductsAsync(int page, int pageSize)
        {
            var query = _context.Products
                .Include(p => p.Seller)
                .Include(p => p.Category)
                .Include(p => p.Images)
                .Include(p => p.Videos)
                .Where(p => p.Status == ProductStatus.Pending);

            var totalCount = await query.CountAsync();
            var products = await query
                .OrderBy(p => p.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResultDto<ProductDto>
            {
                Items = _mapper.Map<List<ProductDto>>(products),
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<ProductDto?> GetProductByIdAsync(int productId)
        {
            var product = await _context.Products
                .Include(p => p.Seller)
                .Include(p => p.Category)
                .Include(p => p.Images)
                .Include(p => p.Videos)
                .FirstOrDefaultAsync(p => p.Id == productId);

            return product != null ? _mapper.Map<ProductDto>(product) : null;
        }

        public async Task<bool> ApproveProductAsync(int productId, string? adminNotes)
        {
            try
            {
                var product = await _context.Products.FindAsync(productId);
                if (product == null) return false;

                product.Status = ProductStatus.Approved;
                product.AdminNotes = adminNotes;
                product.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error approving product {ProductId}", productId);
                return false;
            }
        }

        public async Task<bool> RejectProductAsync(int productId, string reason)
        {
            try
            {
                var product = await _context.Products.FindAsync(productId);
                if (product == null) return false;

                product.Status = ProductStatus.Rejected;
                product.AdminNotes = reason;
                product.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error rejecting product {ProductId}", productId);
                return false;
            }
        }

        public async Task<bool> DeleteProductAsync(int productId)
        {
            try
            {
                var product = await _context.Products.FindAsync(productId);
                if (product == null) return false;

                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting product {ProductId}", productId);
                return false;
            }
        }

        // Auction Management
        public async Task<PagedResultDto<AuctionDto>> GetPendingAuctionsAsync(int page, int pageSize)
        {
            var query = _context.Auctions
                .Include(a => a.Product)
                .ThenInclude(p => p.Seller)
                .Include(a => a.Product.Category)
                .Include(a => a.Product.Images)
                .Include(a => a.Bids)
                .ThenInclude(b => b.Bidder)
                .Where(a => !a.IsApproved && a.Status == AuctionStatus.Pending);

            var totalCount = await query.CountAsync();
            var auctions = await query
                .OrderBy(a => a.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResultDto<AuctionDto>
            {
                Items = _mapper.Map<List<AuctionDto>>(auctions),
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<PagedResultDto<AuctionDto>> GetAllAuctionsAsync(int page, int pageSize, string? status)
        {
            var query = _context.Auctions
                .Include(a => a.Product)
                .ThenInclude(p => p.Seller)
                .Include(a => a.Product.Category)
                .Include(a => a.Product.Images)
                .Include(a => a.Bids)
                .ThenInclude(b => b.Bidder)
                .AsQueryable();

            if (!string.IsNullOrEmpty(status) && Enum.TryParse<AuctionStatus>(status, out var auctionStatus))
            {
                query = query.Where(a => a.Status == auctionStatus);
            }

            var totalCount = await query.CountAsync();
            var auctions = await query
                .OrderByDescending(a => a.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResultDto<AuctionDto>
            {
                Items = _mapper.Map<List<AuctionDto>>(auctions),
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<AuctionDto?> GetAuctionByIdAsync(int auctionId)
        {
            var auction = await _context.Auctions
                .Include(a => a.Product)
                .ThenInclude(p => p.Seller)
                .Include(a => a.Product.Category)
                .Include(a => a.Product.Images)
                .Include(a => a.Bids)
                .ThenInclude(b => b.Bidder)
                .FirstOrDefaultAsync(a => a.Id == auctionId);

            return auction != null ? _mapper.Map<AuctionDto>(auction) : null;
        }

        public async Task<bool> ApproveAuctionAsync(int auctionId, string? adminNotes)
        {
            try
            {
                var auction = await _context.Auctions.FindAsync(auctionId);
                if (auction == null) return false;

                auction.IsApproved = true;
                auction.AdminNotes = adminNotes;
                
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error approving auction {AuctionId}", auctionId);
                return false;
            }
        }

        public async Task<bool> RejectAuctionAsync(int auctionId, string reason)
        {
            try
            {
                var auction = await _context.Auctions.FindAsync(auctionId);
                if (auction == null) return false;

                auction.IsApproved = false;
                auction.AdminNotes = reason;
                auction.Status = AuctionStatus.Cancelled;
                
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error rejecting auction {AuctionId}", auctionId);
                return false;
            }
        }

        // Support Management
        public async Task<PagedResultDto<SupportTicketDto>> GetAllSupportTicketsAsync(int page, int pageSize, string? status, string? priority)
        {
            var query = _context.SupportTickets
                .Include(s => s.User)
                .Include(s => s.AssignedTo)
                .Include(s => s.Messages)
                .AsQueryable();

            if (!string.IsNullOrEmpty(status) && Enum.TryParse<TicketStatus>(status, out var ticketStatus))
            {
                query = query.Where(s => s.Status == ticketStatus);
            }

            if (!string.IsNullOrEmpty(priority) && Enum.TryParse<TicketPriority>(priority, out var ticketPriority))
            {
                query = query.Where(s => s.Priority == ticketPriority);
            }

            var totalCount = await query.CountAsync();
            var tickets = await query
                .OrderByDescending(s => s.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResultDto<SupportTicketDto>
            {
                Items = _mapper.Map<List<SupportTicketDto>>(tickets),
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<SupportTicketDto?> GetSupportTicketByIdAsync(int ticketId)
        {
            var ticket = await _context.SupportTickets
                .Include(s => s.User)
                .Include(s => s.AssignedTo)
                .Include(s => s.Messages)
                .ThenInclude(m => m.Sender)
                .FirstOrDefaultAsync(s => s.Id == ticketId);

            return ticket != null ? _mapper.Map<SupportTicketDto>(ticket) : null;
        }

        public async Task<bool> AssignSupportTicketAsync(int ticketId, int adminId)
        {
            try
            {
                var ticket = await _context.SupportTickets.FindAsync(ticketId);
                if (ticket == null) return false;

                ticket.AssignedToId = adminId;
                ticket.Status = TicketStatus.InProgress;
                ticket.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error assigning support ticket {TicketId}", ticketId);
                return false;
            }
        }

        public async Task<bool> UpdateSupportTicketStatusAsync(int ticketId, string status)
        {
            try
            {
                if (!Enum.TryParse<TicketStatus>(status, out var ticketStatus))
                    return false;

                var ticket = await _context.SupportTickets.FindAsync(ticketId);
                if (ticket == null) return false;

                ticket.Status = ticketStatus;
                ticket.UpdatedAt = DateTime.UtcNow;

                if (ticketStatus == TicketStatus.Resolved || ticketStatus == TicketStatus.Closed)
                {
                    ticket.ResolvedAt = DateTime.UtcNow;
                }

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating support ticket status {TicketId}", ticketId);
                return false;
            }
        }

        // Community Management
        public async Task<PagedResultDto<CommunityPostDto>> GetReportedPostsAsync(int page, int pageSize)
        {
            // For now, we'll return posts that have been downvoted significantly
            // In a real implementation, you'd have a separate reporting system
            var query = _context.CommunityPosts
                .Include(p => p.Author)
                .Include(p => p.Comments)
                .Include(p => p.Votes)
                .Where(p => p.DownVotes > p.UpVotes && p.DownVotes > 5);

            var totalCount = await query.CountAsync();
            var posts = await query
                .OrderByDescending(p => p.DownVotes)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResultDto<CommunityPostDto>
            {
                Items = _mapper.Map<List<CommunityPostDto>>(posts),
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<bool> ModeratePostAsync(int postId, bool isApproved, string? moderationNotes)
        {
            try
            {
                var post = await _context.CommunityPosts.FindAsync(postId);
                if (post == null) return false;

                // In a real implementation, you'd have an approval status field
                // For now, we'll use IsLocked to represent moderated posts
                if (!isApproved)
                {
                    post.IsLocked = true;
                }

                post.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error moderating post {PostId}", postId);
                return false;
            }
        }

        public async Task<bool> LockPostAsync(int postId, bool isLocked)
        {
            try
            {
                var post = await _context.CommunityPosts.FindAsync(postId);
                if (post == null) return false;

                post.IsLocked = isLocked;
                post.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error locking post {PostId}", postId);
                return false;
            }
        }

        public async Task<bool> StickyPostAsync(int postId, bool isSticky)
        {
            try
            {
                var post = await _context.CommunityPosts.FindAsync(postId);
                if (post == null) return false;

                post.IsSticky = isSticky;
                post.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error setting sticky status for post {PostId}", postId);
                return false;
            }
        }

        // Dashboard Statistics
        public async Task<AdminDashboardStatsDto> GetDashboardStatsAsync()
        {
            var stats = new AdminDashboardStatsDto();

            // User statistics
            stats.TotalUsers = await _context.Users.CountAsync();
            stats.TotalSellers = await _context.Users.CountAsync(u => u.Role == UserRole.Seller);
            stats.TotalBuyers = await _context.Users.CountAsync(u => u.Role == UserRole.Buyer);
            stats.TotalAdmins = await _context.Users.CountAsync(u => u.Role == UserRole.Admin);
            stats.ActiveUsers = await _context.Users.CountAsync(u => u.IsActive);

            // Product statistics
            stats.TotalProducts = await _context.Products.CountAsync();
            stats.PendingProducts = await _context.Products.CountAsync(p => p.Status == ProductStatus.Pending);
            stats.ApprovedProducts = await _context.Products.CountAsync(p => p.Status == ProductStatus.Approved);

            // Auction statistics
            stats.PendingAuctions = await _context.Auctions.CountAsync(a => !a.IsApproved && a.Status == AuctionStatus.Pending);
            stats.ActiveAuctions = await _context.Auctions.CountAsync(a => a.Status == AuctionStatus.Active);
            stats.CompletedAuctions = await _context.Auctions.CountAsync(a => a.Status == AuctionStatus.Ended);

            // Support statistics
            stats.OpenSupportTickets = await _context.SupportTickets.CountAsync(s => s.Status == TicketStatus.Open);
            stats.InProgressSupportTickets = await _context.SupportTickets.CountAsync(s => s.Status == TicketStatus.InProgress);
            stats.ResolvedSupportTickets = await _context.SupportTickets.CountAsync(s => s.Status == TicketStatus.Resolved);

            // Community statistics
            stats.ReportedPosts = await _context.CommunityPosts.CountAsync(p => p.DownVotes > p.UpVotes && p.DownVotes > 5);

            // Revenue statistics (simplified)
            var completedAuctions = await _context.Auctions
                .Where(a => a.Status == AuctionStatus.Ended && a.WinningBidderId.HasValue)
                .Include(a => a.Bids)
                .ToListAsync();

            stats.TotalRevenue = completedAuctions.Sum(a => a.Bids.Max(b => b.Amount));
            
            var thisMonth = DateTime.UtcNow.AddDays(-30);
            var monthlyAuctions = completedAuctions.Where(a => a.EndTime >= thisMonth);
            stats.MonthlyRevenue = monthlyAuctions.Sum(a => a.Bids.Max(b => b.Amount));

            return stats;
        }

        public async Task<List<UserRegistrationStatsDto>> GetUserRegistrationStatsAsync(int days)
        {
            var startDate = DateTime.UtcNow.AddDays(-days).Date;
            
            var registrations = await _context.Users
                .Where(u => u.CreatedAt >= startDate)
                .GroupBy(u => u.CreatedAt.Date)
                .Select(g => new UserRegistrationStatsDto
                {
                    Date = g.Key,
                    RegistrationCount = g.Count(),
                    SellerCount = g.Count(u => u.Role == UserRole.Seller),
                    BuyerCount = g.Count(u => u.Role == UserRole.Buyer)
                })
                .OrderBy(s => s.Date)
                .ToListAsync();

            return registrations;
        }

        public async Task<List<ProductStatsDto>> GetProductStatsAsync(int days)
        {
            var startDate = DateTime.UtcNow.AddDays(-days).Date;
            
            var productStats = await _context.Products
                .Where(p => p.CreatedAt >= startDate)
                .GroupBy(p => p.CreatedAt.Date)
                .Select(g => new ProductStatsDto
                {
                    Date = g.Key,
                    ProductsAdded = g.Count(),
                    ProductsApproved = g.Count(p => p.Status == ProductStatus.Approved),
                    ProductsRejected = g.Count(p => p.Status == ProductStatus.Rejected)
                })
                .OrderBy(s => s.Date)
                .ToListAsync();

            return productStats;
        }

        public async Task<List<AuctionStatsDto>> GetAuctionStatsAsync(int days)
        {
            var startDate = DateTime.UtcNow.AddDays(-days).Date;
            
            var auctionStats = await _context.Auctions
                .Where(a => a.CreatedAt >= startDate)
                .Include(a => a.Bids)
                .GroupBy(a => a.CreatedAt.Date)
                .Select(g => new AuctionStatsDto
                {
                    Date = g.Key,
                    AuctionsCreated = g.Count(),
                    AuctionsStarted = g.Count(a => a.Status == AuctionStatus.Active),
                    AuctionsCompleted = g.Count(a => a.Status == AuctionStatus.Ended),
                    TotalBidAmount = g.SelectMany(a => a.Bids).Sum(b => b.Amount)
                })
                .OrderBy(s => s.Date)
                .ToListAsync();

            return auctionStats;
        }
    }
}