using System.ComponentModel.DataAnnotations;

namespace LivestockMarketplace.Api.DTOs
{
    public class SupportTicketCreateDto
    {
        [Required]
        [StringLength(200)]
        public string Subject { get; set; } = string.Empty;
        
        [Required]
        public string Description { get; set; } = string.Empty;
        
        public int Type { get; set; } = 0; // TicketType enum
        
        public int Priority { get; set; } = 1; // TicketPriority enum
    }

    public class SupportTicketDto
    {
        public int Id { get; set; }
        public string Subject { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? ResolvedAt { get; set; }
        
        public UserDto User { get; set; } = null!;
        public UserDto? AssignedTo { get; set; }
        public List<SupportMessageDto> Messages { get; set; } = new();
    }

    public class SupportMessageCreateDto
    {
        [Required]
        public string Message { get; set; } = string.Empty;
    }

    public class SupportMessageDto
    {
        public int Id { get; set; }
        public string Message { get; set; } = string.Empty;
        public bool IsFromUser { get; set; }
        public DateTime CreatedAt { get; set; }
        
        public UserDto Sender { get; set; } = null!;
    }

    public class TicketStatusUpdateDto
    {
        [Required]
        public int Status { get; set; } // TicketStatus enum
    }

    public class TicketAssignmentDto
    {
        [Required]
        public int AssignedToId { get; set; }
    }
}