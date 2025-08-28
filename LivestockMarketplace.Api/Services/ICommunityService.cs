using LivestockMarketplace.Api.DTOs;

namespace LivestockMarketplace.Api.Services
{
    public interface ICommunityService
    {
        // Posts
        Task<CommunityPostDto?> CreatePostAsync(int authorId, CommunityPostCreateDto createDto);
        Task<IEnumerable<CommunityPostDto>> GetPostsAsync(int? userId = null, string? sortBy = "recent", int? postType = null);
        Task<CommunityPostDto?> GetPostByIdAsync(int postId, int? userId = null);
        Task<bool> DeletePostAsync(int postId, int userId);
        Task<bool> TogglePostStickyAsync(int postId);
        Task<bool> TogglePostLockAsync(int postId);
        
        // Comments
        Task<CommunityCommentDto?> CreateCommentAsync(int postId, int authorId, CommunityCommentCreateDto createDto);
        Task<IEnumerable<CommunityCommentDto>> GetPostCommentsAsync(int postId, int? userId = null);
        Task<bool> DeleteCommentAsync(int commentId, int userId);
        
        // Voting
        Task<bool> VoteOnPostAsync(int postId, int userId, bool isUpVote);
        Task<bool> VoteOnCommentAsync(int commentId, int userId, bool isUpVote);
        Task<bool> RemovePostVoteAsync(int postId, int userId);
        Task<bool> RemoveCommentVoteAsync(int commentId, int userId);
    }
}