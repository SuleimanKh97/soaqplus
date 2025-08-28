using Microsoft.EntityFrameworkCore;
using AutoMapper;
using LivestockMarketplace.Api.Data;
using LivestockMarketplace.Api.Models;
using LivestockMarketplace.Api.DTOs;

namespace LivestockMarketplace.Api.Services
{
    public class CommunityService : ICommunityService
    {
        private readonly LivestockMarketplaceContext _context;
        private readonly IMapper _mapper;

        public CommunityService(LivestockMarketplaceContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<CommunityPostDto?> CreatePostAsync(int authorId, CommunityPostCreateDto createDto)
        {
            try
            {
                var author = await _context.Users.FindAsync(authorId);
                if (author == null)
                {
                    return null;
                }

                var post = _mapper.Map<CommunityPost>(createDto);
                post.AuthorId = authorId;
                post.CreatedAt = DateTime.UtcNow;

                _context.CommunityPosts.Add(post);
                await _context.SaveChangesAsync();

                // Load the post with navigation properties
                var savedPost = await _context.CommunityPosts
                    .Include(p => p.Author)
                    .Include(p => p.Comments)
                    .Include(p => p.Votes)
                    .FirstOrDefaultAsync(p => p.Id == post.Id);

                return _mapper.Map<CommunityPostDto>(savedPost);
            }
            catch
            {
                return null;
            }
        }

        public async Task<IEnumerable<CommunityPostDto>> GetPostsAsync(int? userId = null, string? sortBy = "recent", int? postType = null)
        {
            try
            {
                var query = _context.CommunityPosts
                    .Include(p => p.Author)
                    .Include(p => p.Comments)
                    .Include(p => p.Votes)
                    .AsQueryable();

                // Filter by post type if specified
                if (postType.HasValue)
                {
                    query = query.Where(p => (int)p.Type == postType.Value);
                }

                // Apply sorting
                query = sortBy?.ToLower() switch
                {
                    "hot" => query.OrderByDescending(p => p.UpVotes - p.DownVotes)
                                  .ThenByDescending(p => p.CreatedAt),
                    "top" => query.OrderByDescending(p => p.UpVotes),
                    "controversial" => query.OrderByDescending(p => Math.Min(p.UpVotes, p.DownVotes))
                                           .ThenByDescending(p => p.UpVotes + p.DownVotes),
                    _ => query.OrderByDescending(p => p.IsSticky)
                              .ThenByDescending(p => p.CreatedAt)
                };

                var posts = await query.ToListAsync();
                var postDtos = _mapper.Map<IEnumerable<CommunityPostDto>>(posts).ToList();

                // Set user votes if userId is provided
                if (userId.HasValue)
                {
                    var postIds = posts.Select(p => p.Id).ToList();
                    var userVotes = await _context.PostVotes
                        .Where(v => v.UserId == userId.Value && postIds.Contains(v.PostId))
                        .ToListAsync();

                    foreach (var postDto in postDtos)
                    {
                        var vote = userVotes.FirstOrDefault(v => v.PostId == postDto.Id);
                        postDto.UserVote = vote?.IsUpVote == true ? 1 : (vote?.IsUpVote == false ? -1 : null);
                    }
                }

                return postDtos;
            }
            catch
            {
                return new List<CommunityPostDto>();
            }
        }

        public async Task<CommunityPostDto?> GetPostByIdAsync(int postId, int? userId = null)
        {
            try
            {
                var post = await _context.CommunityPosts
                    .Include(p => p.Author)
                    .Include(p => p.Comments)
                    .Include(p => p.Votes)
                    .FirstOrDefaultAsync(p => p.Id == postId);

                if (post == null)
                {
                    return null;
                }

                var postDto = _mapper.Map<CommunityPostDto>(post);

                // Set user vote if userId is provided
                if (userId.HasValue)
                {
                    var userVote = await _context.PostVotes
                        .FirstOrDefaultAsync(v => v.PostId == postId && v.UserId == userId.Value);
                    postDto.UserVote = userVote?.IsUpVote == true ? 1 : (userVote?.IsUpVote == false ? -1 : null);
                }

                return postDto;
            }
            catch
            {
                return null;
            }
        }

        public async Task<bool> DeletePostAsync(int postId, int userId)
        {
            try
            {
                var post = await _context.CommunityPosts
                    .Include(p => p.Author)
                    .FirstOrDefaultAsync(p => p.Id == postId);

                if (post == null)
                {
                    return false;
                }

                var user = await _context.Users.FindAsync(userId);
                if (user == null)
                {
                    return false;
                }

                // Only author or admin can delete
                if (post.AuthorId != userId && user.Role != UserRole.Admin)
                {
                    return false;
                }

                _context.CommunityPosts.Remove(post);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> TogglePostStickyAsync(int postId)
        {
            try
            {
                var post = await _context.CommunityPosts.FindAsync(postId);
                if (post == null)
                {
                    return false;
                }

                post.IsSticky = !post.IsSticky;
                post.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> TogglePostLockAsync(int postId)
        {
            try
            {
                var post = await _context.CommunityPosts.FindAsync(postId);
                if (post == null)
                {
                    return false;
                }

                post.IsLocked = !post.IsLocked;
                post.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<CommunityCommentDto?> CreateCommentAsync(int postId, int authorId, CommunityCommentCreateDto createDto)
        {
            try
            {
                var post = await _context.CommunityPosts.FindAsync(postId);
                var author = await _context.Users.FindAsync(authorId);

                if (post == null || author == null || post.IsLocked)
                {
                    return null;
                }

                // Validate parent comment if specified
                if (createDto.ParentCommentId.HasValue)
                {
                    var parentComment = await _context.CommunityComments
                        .FirstOrDefaultAsync(c => c.Id == createDto.ParentCommentId.Value && c.PostId == postId);
                    if (parentComment == null)
                    {
                        return null;
                    }
                }

                var comment = _mapper.Map<CommunityComment>(createDto);
                comment.PostId = postId;
                comment.AuthorId = authorId;
                comment.CreatedAt = DateTime.UtcNow;

                _context.CommunityComments.Add(comment);
                await _context.SaveChangesAsync();

                // Load the comment with navigation properties
                var savedComment = await _context.CommunityComments
                    .Include(c => c.Author)
                    .Include(c => c.Replies)
                    .Include(c => c.Votes)
                    .FirstOrDefaultAsync(c => c.Id == comment.Id);

                return _mapper.Map<CommunityCommentDto>(savedComment);
            }
            catch
            {
                return null;
            }
        }

        public async Task<IEnumerable<CommunityCommentDto>> GetPostCommentsAsync(int postId, int? userId = null)
        {
            try
            {
                var comments = await _context.CommunityComments
                    .Include(c => c.Author)
                    .Include(c => c.Replies)
                        .ThenInclude(r => r.Author)
                    .Include(c => c.Votes)
                    .Where(c => c.PostId == postId && c.ParentCommentId == null) // Top-level comments only
                    .OrderByDescending(c => c.UpVotes - c.DownVotes)
                    .ThenBy(c => c.CreatedAt)
                    .ToListAsync();

                var commentDtos = _mapper.Map<IEnumerable<CommunityCommentDto>>(comments).ToList();

                // Set user votes if userId is provided
                if (userId.HasValue)
                {
                    await SetCommentUserVotes(commentDtos, userId.Value);
                }

                return commentDtos;
            }
            catch
            {
                return new List<CommunityCommentDto>();
            }
        }

        private async Task SetCommentUserVotes(IEnumerable<CommunityCommentDto> comments, int userId)
        {
            var allCommentIds = GetAllCommentIds(comments);
            var userVotes = await _context.CommentVotes
                .Where(v => v.UserId == userId && allCommentIds.Contains(v.CommentId))
                .ToListAsync();

            SetVotesRecursively(comments, userVotes);
        }

        private List<int> GetAllCommentIds(IEnumerable<CommunityCommentDto> comments)
        {
            var ids = new List<int>();
            foreach (var comment in comments)
            {
                ids.Add(comment.Id);
                if (comment.Replies.Any())
                {
                    ids.AddRange(GetAllCommentIds(comment.Replies));
                }
            }
            return ids;
        }

        private void SetVotesRecursively(IEnumerable<CommunityCommentDto> comments, List<CommentVote> userVotes)
        {
            foreach (var comment in comments)
            {
                var vote = userVotes.FirstOrDefault(v => v.CommentId == comment.Id);
                comment.UserVote = vote?.IsUpVote == true ? 1 : (vote?.IsUpVote == false ? -1 : null);

                if (comment.Replies.Any())
                {
                    SetVotesRecursively(comment.Replies, userVotes);
                }
            }
        }

        public async Task<bool> DeleteCommentAsync(int commentId, int userId)
        {
            try
            {
                var comment = await _context.CommunityComments
                    .Include(c => c.Author)
                    .FirstOrDefaultAsync(c => c.Id == commentId);

                if (comment == null)
                {
                    return false;
                }

                var user = await _context.Users.FindAsync(userId);
                if (user == null)
                {
                    return false;
                }

                // Only author or admin can delete
                if (comment.AuthorId != userId && user.Role != UserRole.Admin)
                {
                    return false;
                }

                // Soft delete - mark as deleted instead of removing
                comment.IsDeleted = true;
                comment.Content = "[deleted]";
                comment.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> VoteOnPostAsync(int postId, int userId, bool isUpVote)
        {
            try
            {
                var post = await _context.CommunityPosts.FindAsync(postId);
                if (post == null)
                {
                    return false;
                }

                var existingVote = await _context.PostVotes
                    .FirstOrDefaultAsync(v => v.PostId == postId && v.UserId == userId);

                if (existingVote != null)
                {
                    // Update existing vote
                    if (existingVote.IsUpVote != isUpVote)
                    {
                        // Change vote direction
                        if (existingVote.IsUpVote)
                        {
                            post.UpVotes--;
                            post.DownVotes++;
                        }
                        else
                        {
                            post.DownVotes--;
                            post.UpVotes++;
                        }
                        existingVote.IsUpVote = isUpVote;
                    }
                    // If same vote, do nothing (vote already exists)
                }
                else
                {
                    // Create new vote
                    var vote = new PostVote
                    {
                        PostId = postId,
                        UserId = userId,
                        IsUpVote = isUpVote,
                        CreatedAt = DateTime.UtcNow
                    };

                    _context.PostVotes.Add(vote);

                    if (isUpVote)
                    {
                        post.UpVotes++;
                    }
                    else
                    {
                        post.DownVotes++;
                    }
                }

                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> VoteOnCommentAsync(int commentId, int userId, bool isUpVote)
        {
            try
            {
                var comment = await _context.CommunityComments.FindAsync(commentId);
                if (comment == null)
                {
                    return false;
                }

                var existingVote = await _context.CommentVotes
                    .FirstOrDefaultAsync(v => v.CommentId == commentId && v.UserId == userId);

                if (existingVote != null)
                {
                    // Update existing vote
                    if (existingVote.IsUpVote != isUpVote)
                    {
                        // Change vote direction
                        if (existingVote.IsUpVote)
                        {
                            comment.UpVotes--;
                            comment.DownVotes++;
                        }
                        else
                        {
                            comment.DownVotes--;
                            comment.UpVotes++;
                        }
                        existingVote.IsUpVote = isUpVote;
                    }
                    // If same vote, do nothing (vote already exists)
                }
                else
                {
                    // Create new vote
                    var vote = new CommentVote
                    {
                        CommentId = commentId,
                        UserId = userId,
                        IsUpVote = isUpVote,
                        CreatedAt = DateTime.UtcNow
                    };

                    _context.CommentVotes.Add(vote);

                    if (isUpVote)
                    {
                        comment.UpVotes++;
                    }
                    else
                    {
                        comment.DownVotes++;
                    }
                }

                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> RemovePostVoteAsync(int postId, int userId)
        {
            try
            {
                var existingVote = await _context.PostVotes
                    .FirstOrDefaultAsync(v => v.PostId == postId && v.UserId == userId);

                if (existingVote == null)
                {
                    return true; // No vote to remove
                }

                var post = await _context.CommunityPosts.FindAsync(postId);
                if (post != null)
                {
                    if (existingVote.IsUpVote)
                    {
                        post.UpVotes--;
                    }
                    else
                    {
                        post.DownVotes--;
                    }
                }

                _context.PostVotes.Remove(existingVote);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> RemoveCommentVoteAsync(int commentId, int userId)
        {
            try
            {
                var existingVote = await _context.CommentVotes
                    .FirstOrDefaultAsync(v => v.CommentId == commentId && v.UserId == userId);

                if (existingVote == null)
                {
                    return true; // No vote to remove
                }

                var comment = await _context.CommunityComments.FindAsync(commentId);
                if (comment != null)
                {
                    if (existingVote.IsUpVote)
                    {
                        comment.UpVotes--;
                    }
                    else
                    {
                        comment.DownVotes--;
                    }
                }

                _context.CommentVotes.Remove(existingVote);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}