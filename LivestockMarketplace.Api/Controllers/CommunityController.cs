using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using LivestockMarketplace.Api.Services;
using LivestockMarketplace.Api.DTOs;

namespace LivestockMarketplace.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CommunityController : ControllerBase
    {
        private readonly ICommunityService _communityService;

        public CommunityController(ICommunityService communityService)
        {
            _communityService = communityService;
        }

        // Posts endpoints
        [HttpPost("posts")]
        public async Task<ActionResult<CommunityPostDto>> CreatePost([FromBody] CommunityPostCreateDto createDto)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var post = await _communityService.CreatePostAsync(userId, createDto);

                if (post == null)
                {
                    return BadRequest(new { message = "Failed to create post" });
                }

                return Ok(post);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        [HttpGet("posts")]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<CommunityPostDto>>> GetPosts(
            [FromQuery] string? sortBy = "recent",
            [FromQuery] int? postType = null)
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                int? userId = string.IsNullOrEmpty(userIdClaim) ? (int?)null : int.Parse(userIdClaim);

                var posts = await _communityService.GetPostsAsync(userId, sortBy, postType);
                return Ok(posts);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        [HttpGet("posts/{postId}")]
        [AllowAnonymous]
        public async Task<ActionResult<CommunityPostDto>> GetPost(int postId)
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                int? userId = string.IsNullOrEmpty(userIdClaim) ? (int?)null : int.Parse(userIdClaim);

                var post = await _communityService.GetPostByIdAsync(postId, userId);

                if (post == null)
                {
                    return NotFound(new { message = "Post not found" });
                }

                return Ok(post);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        [HttpDelete("posts/{postId}")]
        public async Task<ActionResult> DeletePost(int postId)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var result = await _communityService.DeletePostAsync(postId, userId);

                if (!result)
                {
                    return NotFound(new { message = "Post not found or unauthorized" });
                }

                return Ok(new { message = "Post deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        // Comments endpoints
        [HttpPost("posts/{postId}/comments")]
        public async Task<ActionResult<CommunityCommentDto>> CreateComment(int postId, [FromBody] CommunityCommentCreateDto createDto)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var comment = await _communityService.CreateCommentAsync(postId, userId, createDto);

                if (comment == null)
                {
                    return BadRequest(new { message = "Failed to create comment or post is locked" });
                }

                return Ok(comment);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        [HttpGet("posts/{postId}/comments")]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<CommunityCommentDto>>> GetPostComments(int postId)
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                int? userId = string.IsNullOrEmpty(userIdClaim) ? (int?)null : int.Parse(userIdClaim);

                var comments = await _communityService.GetPostCommentsAsync(postId, userId);
                return Ok(comments);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        [HttpDelete("comments/{commentId}")]
        public async Task<ActionResult> DeleteComment(int commentId)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var result = await _communityService.DeleteCommentAsync(commentId, userId);

                if (!result)
                {
                    return NotFound(new { message = "Comment not found or unauthorized" });
                }

                return Ok(new { message = "Comment deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        // Voting endpoints
        [HttpPost("posts/{postId}/vote")]
        public async Task<ActionResult> VoteOnPost(int postId, [FromBody] VoteDto voteDto)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var result = await _communityService.VoteOnPostAsync(postId, userId, voteDto.IsUpVote);

                if (!result)
                {
                    return NotFound(new { message = "Post not found" });
                }

                return Ok(new { message = "Vote recorded successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        [HttpPost("comments/{commentId}/vote")]
        public async Task<ActionResult> VoteOnComment(int commentId, [FromBody] VoteDto voteDto)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var result = await _communityService.VoteOnCommentAsync(commentId, userId, voteDto.IsUpVote);

                if (!result)
                {
                    return NotFound(new { message = "Comment not found" });
                }

                return Ok(new { message = "Vote recorded successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        [HttpDelete("posts/{postId}/vote")]
        public async Task<ActionResult> RemovePostVote(int postId)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var result = await _communityService.RemovePostVoteAsync(postId, userId);

                if (!result)
                {
                    return BadRequest(new { message = "Failed to remove vote" });
                }

                return Ok(new { message = "Vote removed successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        [HttpDelete("comments/{commentId}/vote")]
        public async Task<ActionResult> RemoveCommentVote(int commentId)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var result = await _communityService.RemoveCommentVoteAsync(commentId, userId);

                if (!result)
                {
                    return BadRequest(new { message = "Failed to remove vote" });
                }

                return Ok(new { message = "Vote removed successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        // Admin endpoints
        [HttpPut("posts/{postId}/sticky")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> TogglePostSticky(int postId)
        {
            try
            {
                var result = await _communityService.TogglePostStickyAsync(postId);

                if (!result)
                {
                    return NotFound(new { message = "Post not found" });
                }

                return Ok(new { message = "Post sticky status toggled successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        [HttpPut("posts/{postId}/lock")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> TogglePostLock(int postId)
        {
            try
            {
                var result = await _communityService.TogglePostLockAsync(postId);

                if (!result)
                {
                    return NotFound(new { message = "Post not found" });
                }

                return Ok(new { message = "Post lock status toggled successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        // Special endpoints for livestock advice
        [HttpGet("advice")]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<CommunityPostDto>>> GetAdvicePosts(
            [FromQuery] string? sortBy = "recent")
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                int? userId = string.IsNullOrEmpty(userIdClaim) ? (int?)null : int.Parse(userIdClaim);

                // Get posts of type Advice (2)
                var posts = await _communityService.GetPostsAsync(userId, sortBy, 2);
                return Ok(posts);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        [HttpGet("questions")]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<CommunityPostDto>>> GetQuestionPosts(
            [FromQuery] string? sortBy = "recent")
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                int? userId = string.IsNullOrEmpty(userIdClaim) ? (int?)null : int.Parse(userIdClaim);

                // Get posts of type Question (1)
                var posts = await _communityService.GetPostsAsync(userId, sortBy, 1);
                return Ok(posts);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }
    }
}