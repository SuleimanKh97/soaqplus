using System.ComponentModel.DataAnnotations;

namespace LivestockMarketplace.Api.Models
{
    public class CommunityComment
    {
        public int Id { get; set; }
        
        [Required]
        public string Content { get; set; } = string.Empty;
        
        public int UpVotes { get; set; } = 0;
        
        public int DownVotes { get; set; } = 0;
        
        public bool IsDeleted { get; set; } = false;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime? UpdatedAt { get; set; }
        
        // Foreign Keys
        public int PostId { get; set; }
        public int AuthorId { get; set; }
        public int? ParentCommentId { get; set; } // For nested comments
        
        // Navigation Properties
        public virtual CommunityPost Post { get; set; } = null!;
        public virtual User Author { get; set; } = null!;
        public virtual CommunityComment? ParentComment { get; set; }
        public virtual ICollection<CommunityComment> Replies { get; set; } = new List<CommunityComment>();
        public virtual ICollection<CommentVote> Votes { get; set; } = new List<CommentVote>();
    }
}