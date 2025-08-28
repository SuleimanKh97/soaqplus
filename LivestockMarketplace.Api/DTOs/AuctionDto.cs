using System.ComponentModel.DataAnnotations;

namespace LivestockMarketplace.Api.DTOs
{
    public class AuctionCreateDto
    {
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;
        
        public string? Description { get; set; }
        
        [Required]
        public int ProductId { get; set; }
        
        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal StartingPrice { get; set; }
        
        [Range(0.01, double.MaxValue)]
        public decimal? ReservePrice { get; set; }
        
        [Required]
        public DateTime StartTime { get; set; }
        
        [Required]
        public DateTime EndTime { get; set; }
    }

    public class AuctionDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal StartingPrice { get; set; }
        public decimal? ReservePrice { get; set; }
        public decimal? CurrentHighestBid { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string Status { get; set; } = string.Empty;
        public bool IsApproved { get; set; }
        public string? AdminNotes { get; set; }
        public DateTime CreatedAt { get; set; }
        
        public ProductDto Product { get; set; } = null!;
        public UserDto Seller { get; set; } = null!;
        public UserDto? WinningBidder { get; set; }
        public int BidCount { get; set; }
        public List<BidDto> RecentBids { get; set; } = new();
    }

    public class BidCreateDto
    {
        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal Amount { get; set; }
    }

    public class BidDto
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public bool IsWinning { get; set; }
        public DateTime CreatedAt { get; set; }
        
        public UserDto Bidder { get; set; } = null!;
    }

    public class AuctionApprovalDto
    {
        [Required]
        public bool IsApproved { get; set; }
        
        public string? AdminNotes { get; set; }
    }
}