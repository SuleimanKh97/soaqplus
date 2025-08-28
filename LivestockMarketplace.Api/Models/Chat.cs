using System.ComponentModel.DataAnnotations;

namespace LivestockMarketplace.Api.Models
{
    public class Chat
    {
        public int Id { get; set; }
        
        [Required]
        public string Message { get; set; } = string.Empty;
        
        public bool IsRead { get; set; } = false;
        
        public ChatType Type { get; set; } = ChatType.Direct;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        // Foreign Keys
        public int SenderId { get; set; }
        public int ReceiverId { get; set; }
        public int? ProductId { get; set; } // Optional - for product-related chats
        
        // Navigation Properties
        public virtual User Sender { get; set; } = null!;
        public virtual User Receiver { get; set; } = null!;
        public virtual Product? Product { get; set; }
    }
    
    public enum ChatType
    {
        Direct = 0,
        ProductInquiry = 1,
        Support = 2
    }
}