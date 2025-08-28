using System.ComponentModel.DataAnnotations;

namespace LivestockMarketplace.Api.Models
{
    public class SupportTicket
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(200)]
        public string Subject { get; set; } = string.Empty;
        
        [Required]
        public string Description { get; set; } = string.Empty;
        
        public TicketType Type { get; set; } = TicketType.General;
        
        public TicketPriority Priority { get; set; } = TicketPriority.Medium;
        
        public TicketStatus Status { get; set; } = TicketStatus.Open;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime? UpdatedAt { get; set; }
        
        public DateTime? ResolvedAt { get; set; }
        
        // Foreign Keys
        public int UserId { get; set; }
        public int? AssignedToId { get; set; } // Admin/Support staff
        
        // Navigation Properties
        public virtual User User { get; set; } = null!;
        public virtual User? AssignedTo { get; set; }
        public virtual ICollection<SupportMessage> Messages { get; set; } = new List<SupportMessage>();
    }
    
    public enum TicketType
    {
        General = 0,
        BuyingAdvice = 1,
        TechnicalSupport = 2,
        AccountIssue = 3,
        ProductIssue = 4,
        PaymentIssue = 5,
        ReportAbuse = 6
    }
    
    public enum TicketPriority
    {
        Low = 0,
        Medium = 1,
        High = 2,
        Critical = 3
    }
    
    public enum TicketStatus
    {
        Open = 0,
        InProgress = 1,
        Resolved = 2,
        Closed = 3,
        Cancelled = 4
    }
}