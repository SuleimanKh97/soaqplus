using LivestockMarketplace.Api.DTOs;
using LivestockMarketplace.Api.Models;

namespace LivestockMarketplace.Api.Services
{
    public interface INotificationService
    {
        // Create notifications
        Task<NotificationDto> CreateNotificationAsync(int userId, string title, string message, NotificationType type, 
            int? referenceId = null, string? referenceType = null, string? actionUrl = null);
        Task CreateBulkNotificationAsync(List<int> userIds, string title, string message, NotificationType type,
            int? referenceId = null, string? referenceType = null, string? actionUrl = null);

        // Get notifications
        Task<PagedResultDto<NotificationDto>> GetUserNotificationsAsync(int userId, int page = 1, int pageSize = 20, bool? isRead = null);
        Task<List<NotificationDto>> GetRecentNotificationsAsync(int userId, int limit = 10);
        Task<int> GetUnreadCountAsync(int userId);
        Task<NotificationDto?> GetNotificationByIdAsync(int notificationId, int userId);

        // Mark as read
        Task<bool> MarkAsReadAsync(int notificationId, int userId);
        Task<bool> MarkAllAsReadAsync(int userId);
        Task<bool> MarkMultipleAsReadAsync(List<int> notificationIds, int userId);

        // Delete notifications
        Task<bool> DeleteNotificationAsync(int notificationId, int userId);
        Task<bool> DeleteAllReadAsync(int userId);
        Task<bool> DeleteOldNotificationsAsync(int userId, int olderThanDays = 30);

        // Notification preferences
        Task<NotificationPreferencesDto> GetUserPreferencesAsync(int userId);
        Task<bool> UpdateUserPreferencesAsync(int userId, NotificationPreferencesDto preferences);

        // System notifications
        Task CreateSystemNotificationAsync(string title, string message, NotificationType type = NotificationType.General);
        Task CreateRoleBasedNotificationAsync(string role, string title, string message, NotificationType type);

        // Event-based notifications
        Task NotifyProductApprovalAsync(int productId, bool isApproved, string? adminNotes = null);
        Task NotifyAuctionStartedAsync(int auctionId);
        Task NotifyAuctionEndingAsync(int auctionId, int hoursRemaining = 1);
        Task NotifyBidPlacedAsync(int auctionId, int bidderId, decimal bidAmount);
        Task NotifyNewMessageAsync(int receiverId, int senderId, string senderName);
        Task NotifySupportTicketUpdateAsync(int ticketId, string status);
        Task NotifyCommunityInteractionAsync(int postId, int actorId, string actorName, string actionType);

        // Real-time notifications
        Task SendRealTimeNotificationAsync(int userId, NotificationDto notification);
        Task SendBroadcastNotificationAsync(string title, string message, NotificationType type);
    }
}