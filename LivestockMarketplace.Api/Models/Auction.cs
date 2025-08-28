using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LivestockMarketplace.Api.Models
{
    public class Auction
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;
        
        public string? Description { get; set; }
        
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal StartingPrice { get; set; }
        
        [Column(TypeName = "decimal(18,2)")]
        public decimal? ReservePrice { get; set; }
        
        [Column(TypeName = "decimal(18,2)")]
        public decimal? CurrentHighestBid { get; set; }
        
        [Required]
        public DateTime StartTime { get; set; }
        
        [Required]
        public DateTime EndTime { get; set; }
        
        public AuctionStatus Status { get; set; } = AuctionStatus.Pending;
        
        public bool IsApproved { get; set; } = false;
        
        public string? AdminNotes { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        // Foreign Keys
        public int ProductId { get; set; }
        public int SellerId { get; set; }
        public int? WinningBidderId { get; set; }
        
        // Navigation Properties
        public virtual Product Product { get; set; } = null!;
        public virtual User Seller { get; set; } = null!;
        public virtual User? WinningBidder { get; set; }
        public virtual ICollection<Bid> Bids { get; set; } = new List<Bid>();
    }
    
    public enum AuctionStatus
    {
        Pending = 0,
        Approved = 1,
        Rejected = 2,
        Active = 3,
        Ended = 4,
        Cancelled = 5
    }
}