using LivestockMarketplace.Api.DTOs;

namespace LivestockMarketplace.Api.Services
{
    public interface IAdminService
    {
        // User Management
        Task<PagedResultDto<UserDto>> GetAllUsersAsync(int page, int pageSize, string? searchTerm, string? role);
        Task<UserDto?> GetUserByIdAsync(int userId);
        Task<bool> UpdateUserStatusAsync(int userId, bool isActive);
        Task<bool> UpdateUserRoleAsync(int userId, string role);
        Task<bool> DeleteUserAsync(int userId);

        // Product Management
        Task<PagedResultDto<ProductDto>> GetPendingProductsAsync(int page, int pageSize);
        Task<ProductDto?> GetProductByIdAsync(int productId);
        Task<bool> ApproveProductAsync(int productId, string? adminNotes);
        Task<bool> RejectProductAsync(int productId, string reason);
        Task<bool> DeleteProductAsync(int productId);

        // Auction Management
        Task<PagedResultDto<AuctionDto>> GetPendingAuctionsAsync(int page, int pageSize);
        Task<PagedResultDto<AuctionDto>> GetAllAuctionsAsync(int page, int pageSize, string? status);
        Task<AuctionDto?> GetAuctionByIdAsync(int auctionId);
        Task<bool> ApproveAuctionAsync(int auctionId, string? adminNotes);
        Task<bool> RejectAuctionAsync(int auctionId, string reason);

        // Support Management
        Task<PagedResultDto<SupportTicketDto>> GetAllSupportTicketsAsync(int page, int pageSize, string? status, string? priority);
        Task<SupportTicketDto?> GetSupportTicketByIdAsync(int ticketId);
        Task<bool> AssignSupportTicketAsync(int ticketId, int adminId);
        Task<bool> UpdateSupportTicketStatusAsync(int ticketId, string status);

        // Community Management
        Task<PagedResultDto<CommunityPostDto>> GetReportedPostsAsync(int page, int pageSize);
        Task<bool> ModeratePostAsync(int postId, bool isApproved, string? moderationNotes);
        Task<bool> LockPostAsync(int postId, bool isLocked);
        Task<bool> StickyPostAsync(int postId, bool isSticky);

        // Dashboard Statistics
        Task<AdminDashboardStatsDto> GetDashboardStatsAsync();
        Task<List<UserRegistrationStatsDto>> GetUserRegistrationStatsAsync(int days);
        Task<List<ProductStatsDto>> GetProductStatsAsync(int days);
        Task<List<AuctionStatsDto>> GetAuctionStatsAsync(int days);
    }
}