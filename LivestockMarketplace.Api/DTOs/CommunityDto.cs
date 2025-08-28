using System.ComponentModel.DataAnnotations;

namespace LivestockMarketplace.Api.DTOs
{
    public class CommunityPostCreateDto
    {
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;
        
        [Required]
        public string Content { get; set; } = string.Empty;
        
        public int Type { get; set; } = 0; // PostType enum
    }

    public class CommunityPostDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public int UpVotes { get; set; }
        public int DownVotes { get; set; }
        public int NetVotes => UpVotes - DownVotes;
        public bool IsSticky { get; set; }
        public bool IsLocked { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        
        public UserDto Author { get; set; } = null!;
        public int CommentCount { get; set; }
        public int? UserVote { get; set; } // 1 for upvote, -1 for downvote, null for no vote
    }

    public class CommunityCommentCreateDto
    {
        [Required]
        public string Content { get; set; } = string.Empty;
        
        public int? ParentCommentId { get; set; }
    }

    public class CommunityCommentDto
    {
        public int Id { get; set; }
        public string Content { get; set; } = string.Empty;
        public int UpVotes { get; set; }
        public int DownVotes { get; set; }
        public int NetVotes => UpVotes - DownVotes;
        public bool IsDeleted { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        
        public UserDto Author { get; set; } = null!;
        public int? ParentCommentId { get; set; }
        public List<CommunityCommentDto> Replies { get; set; } = new();
        public int? UserVote { get; set; } // 1 for upvote, -1 for downvote, null for no vote
    }

    public class VoteDto
    {
        [Required]
        public bool IsUpVote { get; set; }
    }
}