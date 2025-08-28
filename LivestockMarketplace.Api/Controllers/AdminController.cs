using LivestockMarketplace.Api.DTOs;
using LivestockMarketplace.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LivestockMarketplace.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _adminService;
        private readonly ILogger<AdminController> _logger;

        public AdminController(IAdminService adminService, ILogger<AdminController> logger)
        {
            _adminService = adminService;
            _logger = logger;
        }

        // Dashboard Statistics
        [HttpGet("dashboard/stats")]
        public async Task<ActionResult<AdminDashboardStatsDto>> GetDashboardStats()
        {
            try
            {
                var stats = await _adminService.GetDashboardStatsAsync();
                return Ok(stats);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting dashboard stats");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("dashboard/user-stats")]
        public async Task<ActionResult<List<UserRegistrationStatsDto>>> GetUserRegistrationStats([FromQuery] int days = 30)
        {
            try
            {
                var stats = await _adminService.GetUserRegistrationStatsAsync(days);
                return Ok(stats);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user registration stats");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("dashboard/product-stats")]
        public async Task<ActionResult<List<ProductStatsDto>>> GetProductStats([FromQuery] int days = 30)
        {
            try
            {
                var stats = await _adminService.GetProductStatsAsync(days);
                return Ok(stats);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting product stats");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("dashboard/auction-stats")]
        public async Task<ActionResult<List<AuctionStatsDto>>> GetAuctionStats([FromQuery] int days = 30)
        {
            try
            {
                var stats = await _adminService.GetAuctionStatsAsync(days);
                return Ok(stats);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting auction stats");
                return StatusCode(500, "Internal server error");
            }
        }

        // User Management
        [HttpGet("users")]
        public async Task<ActionResult<PagedResultDto<UserDto>>> GetAllUsers(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? searchTerm = null,
            [FromQuery] string? role = null)
        {
            try
            {
                var users = await _adminService.GetAllUsersAsync(page, pageSize, searchTerm, role);
                return Ok(users);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting users");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("users/{userId}")]
        public async Task<ActionResult<UserDto>> GetUserById(int userId)
        {
            try
            {
                var user = await _adminService.GetUserByIdAsync(userId);
                if (user == null)
                    return NotFound("User not found");

                return Ok(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user {UserId}", userId);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPut("users/{userId}/status")]
        public async Task<ActionResult> UpdateUserStatus(int userId, [FromBody] UserUpdateDto updateDto)
        {
            try
            {
                var success = await _adminService.UpdateUserStatusAsync(userId, updateDto.IsActive);
                if (!success)
                    return NotFound("User not found");

                return Ok(new { message = "User status updated successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating user status {UserId}", userId);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPut("users/{userId}/role")]
        public async Task<ActionResult> UpdateUserRole(int userId, [FromBody] UserRoleUpdateDto roleDto)
        {
            try
            {
                var success = await _adminService.UpdateUserRoleAsync(userId, roleDto.Role);
                if (!success)
                    return NotFound("User not found");

                return Ok(new { message = "User role updated successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating user role {UserId}", userId);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpDelete("users/{userId}")]
        public async Task<ActionResult> DeleteUser(int userId)
        {
            try
            {
                var success = await _adminService.DeleteUserAsync(userId);
                if (!success)
                    return NotFound("User not found");

                return Ok(new { message = "User deleted successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting user {UserId}", userId);
                return StatusCode(500, "Internal server error");
            }
        }

        // Product Management
        [HttpGet("products/pending")]
        public async Task<ActionResult<PagedResultDto<ProductDto>>> GetPendingProducts(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            try
            {
                var products = await _adminService.GetPendingProductsAsync(page, pageSize);
                return Ok(products);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting pending products");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("products/{productId}")]
        public async Task<ActionResult<ProductDto>> GetProductById(int productId)
        {
            try
            {
                var product = await _adminService.GetProductByIdAsync(productId);
                if (product == null)
                    return NotFound("Product not found");

                return Ok(product);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting product {ProductId}", productId);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost("products/{productId}/approve")]
        public async Task<ActionResult> ApproveProduct(int productId, [FromBody] ProductModerationDto moderationDto)
        {
            try
            {
                if (moderationDto.IsApproved)
                {
                    var success = await _adminService.ApproveProductAsync(productId, moderationDto.AdminNotes);
                    if (!success)
                        return NotFound("Product not found");

                    return Ok(new { message = "Product approved successfully" });
                }
                else
                {
                    var success = await _adminService.RejectProductAsync(productId, moderationDto.RejectionReason ?? "No reason provided");
                    if (!success)
                        return NotFound("Product not found");

                    return Ok(new { message = "Product rejected successfully" });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error moderating product {ProductId}", productId);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpDelete("products/{productId}")]
        public async Task<ActionResult> DeleteProduct(int productId)
        {
            try
            {
                var success = await _adminService.DeleteProductAsync(productId);
                if (!success)
                    return NotFound("Product not found");

                return Ok(new { message = "Product deleted successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting product {ProductId}", productId);
                return StatusCode(500, "Internal server error");
            }
        }

        // Auction Management
        [HttpGet("auctions/pending")]
        public async Task<ActionResult<PagedResultDto<AuctionDto>>> GetPendingAuctions(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            try
            {
                var auctions = await _adminService.GetPendingAuctionsAsync(page, pageSize);
                return Ok(auctions);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting pending auctions");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("auctions")]
        public async Task<ActionResult<PagedResultDto<AuctionDto>>> GetAllAuctions(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? status = null)
        {
            try
            {
                var auctions = await _adminService.GetAllAuctionsAsync(page, pageSize, status);
                return Ok(auctions);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting auctions");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("auctions/{auctionId}")]
        public async Task<ActionResult<AuctionDto>> GetAuctionById(int auctionId)
        {
            try
            {
                var auction = await _adminService.GetAuctionByIdAsync(auctionId);
                if (auction == null)
                    return NotFound("Auction not found");

                return Ok(auction);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting auction {AuctionId}", auctionId);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost("auctions/{auctionId}/approve")]
        public async Task<ActionResult> ApproveAuction(int auctionId, [FromBody] AuctionApprovalDto approvalDto)
        {
            try
            {
                if (approvalDto.IsApproved)
                {
                    var success = await _adminService.ApproveAuctionAsync(auctionId, approvalDto.AdminNotes);
                    if (!success)
                        return NotFound("Auction not found");

                    return Ok(new { message = "Auction approved successfully" });
                }
                else
                {
                    var success = await _adminService.RejectAuctionAsync(auctionId, approvalDto.AdminNotes ?? "No reason provided");
                    if (!success)
                        return NotFound("Auction not found");

                    return Ok(new { message = "Auction rejected successfully" });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error moderating auction {AuctionId}", auctionId);
                return StatusCode(500, "Internal server error");
            }
        }

        // Support Management
        [HttpGet("support-tickets")]
        public async Task<ActionResult<PagedResultDto<SupportTicketDto>>> GetAllSupportTickets(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? status = null,
            [FromQuery] string? priority = null)
        {
            try
            {
                var tickets = await _adminService.GetAllSupportTicketsAsync(page, pageSize, status, priority);
                return Ok(tickets);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting support tickets");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("support-tickets/{ticketId}")]
        public async Task<ActionResult<SupportTicketDto>> GetSupportTicketById(int ticketId)
        {
            try
            {
                var ticket = await _adminService.GetSupportTicketByIdAsync(ticketId);
                if (ticket == null)
                    return NotFound("Support ticket not found");

                return Ok(ticket);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting support ticket {TicketId}", ticketId);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost("support-tickets/{ticketId}/assign")]
        public async Task<ActionResult> AssignSupportTicket(int ticketId, [FromBody] SupportTicketAssignmentDto assignmentDto)
        {
            try
            {
                var success = await _adminService.AssignSupportTicketAsync(ticketId, assignmentDto.AdminId);
                if (!success)
                    return NotFound("Support ticket not found");

                return Ok(new { message = "Support ticket assigned successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error assigning support ticket {TicketId}", ticketId);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPut("support-tickets/{ticketId}/status")]
        public async Task<ActionResult> UpdateSupportTicketStatus(int ticketId, [FromBody] SupportTicketStatusUpdateDto statusDto)
        {
            try
            {
                var success = await _adminService.UpdateSupportTicketStatusAsync(ticketId, statusDto.Status);
                if (!success)
                    return NotFound("Support ticket not found or invalid status");

                return Ok(new { message = "Support ticket status updated successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating support ticket status {TicketId}", ticketId);
                return StatusCode(500, "Internal server error");
            }
        }

        // Community Management
        [HttpGet("community/reported-posts")]
        public async Task<ActionResult<PagedResultDto<CommunityPostDto>>> GetReportedPosts(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            try
            {
                var posts = await _adminService.GetReportedPostsAsync(page, pageSize);
                return Ok(posts);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting reported posts");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost("community/posts/{postId}/moderate")]
        public async Task<ActionResult> ModeratePost(int postId, [FromBody] PostModerationDto moderationDto)
        {
            try
            {
                var success = await _adminService.ModeratePostAsync(postId, moderationDto.IsApproved, moderationDto.ModerationNotes);
                if (!success)
                    return NotFound("Post not found");

                return Ok(new { message = "Post moderated successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error moderating post {PostId}", postId);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPut("community/posts/{postId}/status")]
        public async Task<ActionResult> UpdatePostStatus(int postId, [FromBody] PostStatusUpdateDto statusDto)
        {
            try
            {
                var success = true;

                if (statusDto.IsLocked.HasValue)
                {
                    success = await _adminService.LockPostAsync(postId, statusDto.IsLocked.Value);
                }

                if (success && statusDto.IsSticky.HasValue)
                {
                    success = await _adminService.StickyPostAsync(postId, statusDto.IsSticky.Value);
                }

                if (!success)
                    return NotFound("Post not found");

                return Ok(new { message = "Post status updated successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating post status {PostId}", postId);
                return StatusCode(500, "Internal server error");
            }
        }
    }
}