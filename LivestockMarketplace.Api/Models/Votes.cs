using System.ComponentModel.DataAnnotations;

namespace LivestockMarketplace.Api.Models
{
    public class PostVote
    {
        public int Id { get; set; }
        
        public bool IsUpVote { get; set; } // true for upvote, false for downvote
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        // Foreign Keys
        public int PostId { get; set; }
        public int UserId { get; set; }
        
        // Navigation Properties
        public virtual CommunityPost Post { get; set; } = null!;
        public virtual User User { get; set; } = null!;
    }
    
    public class CommentVote
    {
        public int Id { get; set; }
        
        public bool IsUpVote { get; set; } // true for upvote, false for downvote
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        // Foreign Keys
        public int CommentId { get; set; }
        public int UserId { get; set; }
        
        // Navigation Properties
        public virtual CommunityComment Comment { get; set; } = null!;
        public virtual User User { get; set; } = null!;
    }
}