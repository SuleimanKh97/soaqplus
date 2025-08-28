using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LivestockMarketplace.Api.Models
{
    public class Bid
    {
        public int Id { get; set; }
        
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }
        
        public bool IsWinning { get; set; } = false;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        // Foreign Keys
        public int AuctionId { get; set; }
        public int BidderId { get; set; }
        
        // Navigation Properties
        public virtual Auction Auction { get; set; } = null!;
        public virtual User Bidder { get; set; } = null!;
    }
}