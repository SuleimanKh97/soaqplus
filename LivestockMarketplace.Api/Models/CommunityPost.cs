using System.ComponentModel.DataAnnotations;

namespace LivestockMarketplace.Api.Models
{
    public class CommunityPost
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;
        
        [Required]
        public string Content { get; set; } = string.Empty;
        
        public PostType Type { get; set; } = PostType.Discussion;
        
        public int UpVotes { get; set; } = 0;
        
        public int DownVotes { get; set; } = 0;
        
        public bool IsSticky { get; set; } = false;
        
        public bool IsLocked { get; set; } = false;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime? UpdatedAt { get; set; }
        
        // Foreign Key
        public int AuthorId { get; set; }
        
        // Navigation Properties
        public virtual User Author { get; set; } = null!;
        public virtual ICollection<CommunityComment> Comments { get; set; } = new List<CommunityComment>();
        public virtual ICollection<PostVote> Votes { get; set; } = new List<PostVote>();
    }
    
    public enum PostType
    {
        Discussion = 0,
        Question = 1,
        Advice = 2,
        News = 3,
        Tips = 4
    }
}