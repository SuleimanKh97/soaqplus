using LivestockMarketplace.Api.DTOs;
using LivestockMarketplace.Api.Models;
using LivestockMarketplace.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LivestockMarketplace.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class NotificationController : ControllerBase
    {
        private readonly INotificationService _notificationService;
        private readonly ILogger<NotificationController> _logger;

        public NotificationController(INotificationService notificationService, ILogger<NotificationController> logger)
        {
            _notificationService = notificationService;
            _logger = logger;
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(userIdClaim, out var userId) ? userId : 0;
        }

        private bool IsAdmin()
        {
            return User.IsInRole("Admin");
        }

        // Get user notifications with filtering and pagination
        [HttpGet]
        public async Task<ActionResult<PagedResultDto<NotificationDto>>> GetNotifications(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            [FromQuery] bool? isRead = null,
            [FromQuery] NotificationType? type = null,
            [FromQuery] DateTime? fromDate = null,
            [FromQuery] DateTime? toDate = null)
        {
            try
            {
                var userId = GetCurrentUserId();
                if (userId == 0)
                    return Unauthorized();

                var notifications = await _notificationService.GetUserNotificationsAsync(userId, page, pageSize, isRead);
                
                // Additional filtering by type and date if specified
                if (type.HasValue || fromDate.HasValue || toDate.HasValue)
                {
                    var filteredItems = notifications.Items.AsQueryable();
                    
                    if (type.HasValue)
                        filteredItems = filteredItems.Where(n => n.Type == type.Value);
                    
                    if (fromDate.HasValue)
                        filteredItems = filteredItems.Where(n => n.CreatedAt >= fromDate.Value);
                    
                    if (toDate.HasValue)
                        filteredItems = filteredItems.Where(n => n.CreatedAt <= toDate.Value);
                    
                    notifications.Items = filteredItems.ToList();
                    notifications.TotalCount = filteredItems.Count();
                }

                return Ok(notifications);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting notifications for user");
                return StatusCode(500, "Internal server error");
            }
        }

        // Get recent notifications
        [HttpGet("recent")]
        public async Task<ActionResult<List<NotificationDto>>> GetRecentNotifications([FromQuery] int limit = 10)
        {
            try
            {
                var userId = GetCurrentUserId();
                if (userId == 0)
                    return Unauthorized();

                var notifications = await _notificationService.GetRecentNotificationsAsync(userId, limit);
                return Ok(notifications);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting recent notifications for user");
                return StatusCode(500, "Internal server error");
            }
        }

        // Get unread count
        [HttpGet("unread-count")]
        public async Task<ActionResult<int>> GetUnreadCount()
        {
            try
            {
                var userId = GetCurrentUserId();
                if (userId == 0)
                    return Unauthorized();

                var count = await _notificationService.GetUnreadCountAsync(userId);
                return Ok(count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting unread count for user");
                return StatusCode(500, "Internal server error");
            }
        }

        // Get specific notification
        [HttpGet("{notificationId}")]
        public async Task<ActionResult<NotificationDto>> GetNotification(int notificationId)
        {
            try
            {
                var userId = GetCurrentUserId();
                if (userId == 0)
                    return Unauthorized();

                var notification = await _notificationService.GetNotificationByIdAsync(notificationId, userId);
                if (notification == null)
                    return NotFound("Notification not found");

                return Ok(notification);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting notification {NotificationId}", notificationId);
                return StatusCode(500, "Internal server error");
            }
        }

        // Mark notification as read
        [HttpPut("{notificationId}/read")]
        public async Task<ActionResult> MarkAsRead(int notificationId)
        {
            try
            {
                var userId = GetCurrentUserId();
                if (userId == 0)
                    return Unauthorized();

                var success = await _notificationService.MarkAsReadAsync(notificationId, userId);
                if (!success)
                    return NotFound("Notification not found or already read");

                return Ok(new { message = "Notification marked as read" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error marking notification as read {NotificationId}", notificationId);
                return StatusCode(500, "Internal server error");
            }
        }

        // Mark all notifications as read
        [HttpPut("mark-all-read")]
        public async Task<ActionResult> MarkAllAsRead()
        {
            try
            {
                var userId = GetCurrentUserId();
                if (userId == 0)
                    return Unauthorized();

                var success = await _notificationService.MarkAllAsReadAsync(userId);
                if (!success)
                    return BadRequest("Failed to mark notifications as read");

                return Ok(new { message = "All notifications marked as read" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error marking all notifications as read for user");
                return StatusCode(500, "Internal server error");
            }
        }

        // Mark multiple notifications as read
        [HttpPut("mark-read")]
        public async Task<ActionResult> MarkMultipleAsRead([FromBody] MarkNotificationsReadDto markReadDto)
        {
            try
            {
                var userId = GetCurrentUserId();
                if (userId == 0)
                    return Unauthorized();

                var success = await _notificationService.MarkMultipleAsReadAsync(markReadDto.NotificationIds, userId);
                if (!success)
                    return BadRequest("Failed to mark notifications as read");

                return Ok(new { message = "Notifications marked as read" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error marking multiple notifications as read for user");
                return StatusCode(500, "Internal server error");
            }
        }

        // Delete notification
        [HttpDelete("{notificationId}")]
        public async Task<ActionResult> DeleteNotification(int notificationId)
        {
            try
            {
                var userId = GetCurrentUserId();
                if (userId == 0)
                    return Unauthorized();

                var success = await _notificationService.DeleteNotificationAsync(notificationId, userId);
                if (!success)
                    return NotFound("Notification not found");

                return Ok(new { message = "Notification deleted" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting notification {NotificationId}", notificationId);
                return StatusCode(500, "Internal server error");
            }
        }

        // Delete all read notifications
        [HttpDelete("read")]
        public async Task<ActionResult> DeleteAllRead()
        {
            try
            {
                var userId = GetCurrentUserId();
                if (userId == 0)
                    return Unauthorized();

                var success = await _notificationService.DeleteAllReadAsync(userId);
                if (!success)
                    return BadRequest("Failed to delete read notifications");

                return Ok(new { message = "All read notifications deleted" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting all read notifications for user");
                return StatusCode(500, "Internal server error");
            }
        }

        // Delete old notifications
        [HttpDelete("old")]
        public async Task<ActionResult> DeleteOldNotifications([FromQuery] int olderThanDays = 30)
        {
            try
            {
                var userId = GetCurrentUserId();
                if (userId == 0)
                    return Unauthorized();

                var success = await _notificationService.DeleteOldNotificationsAsync(userId, olderThanDays);
                if (!success)
                    return BadRequest("Failed to delete old notifications");

                return Ok(new { message = $"Notifications older than {olderThanDays} days deleted" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting old notifications for user");
                return StatusCode(500, "Internal server error");
            }
        }

        // Get notification preferences
        [HttpGet("preferences")]
        public async Task<ActionResult<NotificationPreferencesDto>> GetPreferences()
        {
            try
            {
                var userId = GetCurrentUserId();
                if (userId == 0)
                    return Unauthorized();

                var preferences = await _notificationService.GetUserPreferencesAsync(userId);
                return Ok(preferences);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting notification preferences for user");
                return StatusCode(500, "Internal server error");
            }
        }

        // Update notification preferences
        [HttpPut("preferences")]
        public async Task<ActionResult> UpdatePreferences([FromBody] NotificationPreferencesDto preferences)
        {
            try
            {
                var userId = GetCurrentUserId();
                if (userId == 0)
                    return Unauthorized();

                preferences.UserId = userId; // Ensure the preference is for the current user
                var success = await _notificationService.UpdateUserPreferencesAsync(userId, preferences);
                if (!success)
                    return BadRequest("Failed to update notification preferences");

                return Ok(new { message = "Notification preferences updated" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating notification preferences for user");
                return StatusCode(500, "Internal server error");
            }
        }

        // Admin only: Create system notification
        [HttpPost("system")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> CreateSystemNotification([FromBody] SystemNotificationDto systemNotificationDto)
        {
            try
            {
                await _notificationService.CreateSystemNotificationAsync(
                    systemNotificationDto.Title,
                    systemNotificationDto.Message,
                    systemNotificationDto.Type
                );

                return Ok(new { message = "System notification created and sent to all users" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating system notification");
                return StatusCode(500, "Internal server error");
            }
        }

        // Admin only: Create role-based notification
        [HttpPost("role-based")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> CreateRoleBasedNotification([FromBody] RoleBasedNotificationDto roleNotificationDto)
        {
            try
            {
                await _notificationService.CreateRoleBasedNotificationAsync(
                    roleNotificationDto.Role,
                    roleNotificationDto.Title,
                    roleNotificationDto.Message,
                    roleNotificationDto.Type
                );

                return Ok(new { message = $"Notification sent to all users with role: {roleNotificationDto.Role}" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating role-based notification");
                return StatusCode(500, "Internal server error");
            }
        }

        // Admin only: Send broadcast notification (real-time only)
        [HttpPost("broadcast")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> SendBroadcast([FromBody] SystemNotificationDto broadcastDto)
        {
            try
            {
                await _notificationService.SendBroadcastNotificationAsync(
                    broadcastDto.Title,
                    broadcastDto.Message,
                    broadcastDto.Type
                );

                return Ok(new { message = "Broadcast notification sent to all connected users" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending broadcast notification");
                return StatusCode(500, "Internal server error");
            }
        }

        // Admin only: Create notification for specific user
        [HttpPost("user/{targetUserId}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<NotificationDto>> CreateUserNotification(
            int targetUserId, 
            [FromBody] CreateNotificationDto notificationDto)
        {
            try
            {
                var notification = await _notificationService.CreateNotificationAsync(
                    targetUserId,
                    notificationDto.Title,
                    notificationDto.Message,
                    notificationDto.Type,
                    notificationDto.ReferenceId,
                    notificationDto.ReferenceType,
                    notificationDto.ActionUrl
                );

                return Ok(notification);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating notification for user {UserId}", targetUserId);
                return StatusCode(500, "Internal server error");
            }
        }

        // Admin only: Create bulk notification
        [HttpPost("bulk")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> CreateBulkNotification([FromBody] BulkNotificationDto bulkDto)
        {
            try
            {
                await _notificationService.CreateBulkNotificationAsync(
                    bulkDto.UserIds,
                    bulkDto.Title,
                    bulkDto.Message,
                    bulkDto.Type,
                    bulkDto.ReferenceId,
                    bulkDto.ReferenceType,
                    bulkDto.ActionUrl
                );

                return Ok(new { message = $"Notification sent to {bulkDto.UserIds.Count} users" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating bulk notification");
                return StatusCode(500, "Internal server error");
            }
        }
    }
}