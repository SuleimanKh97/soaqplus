using System.ComponentModel.DataAnnotations;

namespace LivestockMarketplace.Api.DTOs
{
    public class ChatMessageDto
    {
        [Required]
        public string Message { get; set; } = string.Empty;
        
        [Required]
        public int ReceiverId { get; set; }
        
        public int? ProductId { get; set; }
        
        public int Type { get; set; } = 0; // ChatType enum
    }

    public class ChatDto
    {
        public int Id { get; set; }
        public string Message { get; set; } = string.Empty;
        public bool IsRead { get; set; }
        public string Type { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        
        public UserDto Sender { get; set; } = null!;
        public UserDto Receiver { get; set; } = null!;
        public ProductDto? Product { get; set; }
    }

    public class ChatListDto
    {
        public int ParticipantId { get; set; }
        public string ParticipantName { get; set; } = string.Empty;
        public string LastMessage { get; set; } = string.Empty;
        public DateTime LastMessageTime { get; set; }
        public int UnreadCount { get; set; }
    }
}