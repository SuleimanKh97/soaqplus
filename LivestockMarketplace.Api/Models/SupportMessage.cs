using System.ComponentModel.DataAnnotations;

namespace LivestockMarketplace.Api.Models
{
    public class SupportMessage
    {
        public int Id { get; set; }
        
        [Required]
        public string Message { get; set; } = string.Empty;
        
        public bool IsFromUser { get; set; } = true; // true if from user, false if from support
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        // Foreign Keys
        public int TicketId { get; set; }
        public int SenderId { get; set; }
        
        // Navigation Properties
        public virtual SupportTicket Ticket { get; set; } = null!;
        public virtual User Sender { get; set; } = null!;
    }
}