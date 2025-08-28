using System.ComponentModel.DataAnnotations;

namespace LivestockMarketplace.Api.Models
{
    public class Notification
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;
        
        [Required]
        public string Message { get; set; } = string.Empty;
        
        [Required]
        public NotificationType Type { get; set; }
        
        public bool IsRead { get; set; } = false;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime? ReadAt { get; set; }
        
        // Optional reference data
        public int? ReferenceId { get; set; } // ID of related entity (product, auction, etc.)
        public string? ReferenceType { get; set; } // Type of entity (Product, Auction, Message, etc.)
        public string? ActionUrl { get; set; } // URL to navigate to when clicked
        
        // Foreign Key
        public int UserId { get; set; }
        
        // Navigation Property
        public virtual User User { get; set; } = null!;
    }
    
    public enum NotificationType
    {
        General = 0,
        ProductApproved = 1,
        ProductRejected = 2,
        AuctionStarted = 3,
        AuctionEnding = 4,
        AuctionWon = 5,
        AuctionLost = 6,
        BidPlaced = 7,
        BidOutbid = 8,
        NewMessage = 9,
        SupportTicketUpdate = 10,
        CommunityPostReply = 11,
        CommunityPostVoted = 12,
        SystemMaintenance = 13,
        PriceAlert = 14,
        WeeklyAuctionSchedule = 15
    }
}