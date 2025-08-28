using System.ComponentModel.DataAnnotations;

namespace LivestockMarketplace.Api.DTOs
{
    public class PagedResultDto<T>
    {
        public List<T> Items { get; set; } = new();
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
        public bool HasNextPage => Page < TotalPages;
        public bool HasPreviousPage => Page > 1;
    }

    public class AdminDashboardStatsDto
    {
        public int TotalUsers { get; set; }
        public int TotalSellers { get; set; }
        public int TotalBuyers { get; set; }
        public int TotalAdmins { get; set; }
        public int ActiveUsers { get; set; }
        public int PendingProducts { get; set; }
        public int ApprovedProducts { get; set; }
        public int TotalProducts { get; set; }
        public int PendingAuctions { get; set; }
        public int ActiveAuctions { get; set; }
        public int CompletedAuctions { get; set; }
        public int OpenSupportTickets { get; set; }
        public int InProgressSupportTickets { get; set; }
        public int ResolvedSupportTickets { get; set; }
        public int ReportedPosts { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal MonthlyRevenue { get; set; }
    }

    public class UserRegistrationStatsDto
    {
        public DateTime Date { get; set; }
        public int RegistrationCount { get; set; }
        public int SellerCount { get; set; }
        public int BuyerCount { get; set; }
    }

    public class ProductStatsDto
    {
        public DateTime Date { get; set; }
        public int ProductsAdded { get; set; }
        public int ProductsApproved { get; set; }
        public int ProductsRejected { get; set; }
    }

    public class AuctionStatsDto
    {
        public DateTime Date { get; set; }
        public int AuctionsCreated { get; set; }
        public int AuctionsStarted { get; set; }
        public int AuctionsCompleted { get; set; }
        public decimal TotalBidAmount { get; set; }
    }

    public class UserUpdateDto
    {
        [Required]
        public bool IsActive { get; set; }
    }

    public class UserRoleUpdateDto
    {
        [Required]
        [StringLength(50)]
        public string Role { get; set; } = string.Empty;
    }

    public class ProductModerationDto
    {
        [Required]
        public bool IsApproved { get; set; }
        
        public string? AdminNotes { get; set; }
        
        public string? RejectionReason { get; set; }
    }

    public class PostModerationDto
    {
        [Required]
        public bool IsApproved { get; set; }
        
        public string? ModerationNotes { get; set; }
    }

    public class PostStatusUpdateDto
    {
        public bool? IsLocked { get; set; }
        public bool? IsSticky { get; set; }
    }

    public class SupportTicketAssignmentDto
    {
        [Required]
        public int AdminId { get; set; }
    }

    public class SupportTicketStatusUpdateDto
    {
        [Required]
        [StringLength(50)]
        public string Status { get; set; } = string.Empty;
    }
}