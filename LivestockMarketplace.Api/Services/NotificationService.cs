using AutoMapper;
using LivestockMarketplace.Api.Data;
using LivestockMarketplace.Api.DTOs;
using LivestockMarketplace.Api.Hubs;
using LivestockMarketplace.Api.Models;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace LivestockMarketplace.Api.Services
{
    public class NotificationService : INotificationService
    {
        private readonly LivestockMarketplaceContext _context;
        private readonly IMapper _mapper;
        private readonly IHubContext<ChatHub> _hubContext;
        private readonly ILogger<NotificationService> _logger;

        public NotificationService(
            LivestockMarketplaceContext context,
            IMapper mapper,
            IHubContext<ChatHub> hubContext,
            ILogger<NotificationService> logger)
        {
            _context = context;
            _mapper = mapper;
            _hubContext = hubContext;
            _logger = logger;
        }

        public async Task<NotificationDto> CreateNotificationAsync(int userId, string title, string message, NotificationType type,
            int? referenceId = null, string? referenceType = null, string? actionUrl = null)
        {
            try
            {
                var notification = new Notification
                {
                    UserId = userId,
                    Title = title,
                    Message = message,
                    Type = type,
                    ReferenceId = referenceId,
                    ReferenceType = referenceType,
                    ActionUrl = actionUrl,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Notifications.Add(notification);
                await _context.SaveChangesAsync();

                var notificationDto = _mapper.Map<NotificationDto>(notification);

                // Send real-time notification
                await SendRealTimeNotificationAsync(userId, notificationDto);

                return notificationDto;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating notification for user {UserId}", userId);
                throw;
            }
        }

        public async Task CreateBulkNotificationAsync(List<int> userIds, string title, string message, NotificationType type,
            int? referenceId = null, string? referenceType = null, string? actionUrl = null)
        {
            try
            {
                var notifications = userIds.Select(userId => new Notification
                {
                    UserId = userId,
                    Title = title,
                    Message = message,
                    Type = type,
                    ReferenceId = referenceId,
                    ReferenceType = referenceType,
                    ActionUrl = actionUrl,
                    CreatedAt = DateTime.UtcNow
                }).ToList();

                _context.Notifications.AddRange(notifications);
                await _context.SaveChangesAsync();

                // Send real-time notifications
                var notificationDtos = _mapper.Map<List<NotificationDto>>(notifications);
                var tasks = notificationDtos.Select(dto => 
                    SendRealTimeNotificationAsync(dto.UserId, dto)).ToList();
                
                await Task.WhenAll(tasks);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating bulk notifications for users {UserIds}", string.Join(",", userIds));
                throw;
            }
        }

        public async Task<PagedResultDto<NotificationDto>> GetUserNotificationsAsync(int userId, int page = 1, int pageSize = 20, bool? isRead = null)
        {
            try
            {
                var query = _context.Notifications
                    .Where(n => n.UserId == userId);

                if (isRead.HasValue)
                {
                    query = query.Where(n => n.IsRead == isRead.Value);
                }

                var totalCount = await query.CountAsync();
                var notifications = await query
                    .OrderByDescending(n => n.CreatedAt)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                return new PagedResultDto<NotificationDto>
                {
                    Items = _mapper.Map<List<NotificationDto>>(notifications),
                    TotalCount = totalCount,
                    Page = page,
                    PageSize = pageSize
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting notifications for user {UserId}", userId);
                throw;
            }
        }

        public async Task<List<NotificationDto>> GetRecentNotificationsAsync(int userId, int limit = 10)
        {
            try
            {
                var notifications = await _context.Notifications
                    .Where(n => n.UserId == userId)
                    .OrderByDescending(n => n.CreatedAt)
                    .Take(limit)
                    .ToListAsync();

                return _mapper.Map<List<NotificationDto>>(notifications);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting recent notifications for user {UserId}", userId);
                return new List<NotificationDto>();
            }
        }

        public async Task<int> GetUnreadCountAsync(int userId)
        {
            try
            {
                return await _context.Notifications
                    .Where(n => n.UserId == userId && !n.IsRead)
                    .CountAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting unread count for user {UserId}", userId);
                return 0;
            }
        }

        public async Task<NotificationDto?> GetNotificationByIdAsync(int notificationId, int userId)
        {
            try
            {
                var notification = await _context.Notifications
                    .FirstOrDefaultAsync(n => n.Id == notificationId && n.UserId == userId);

                return notification != null ? _mapper.Map<NotificationDto>(notification) : null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting notification {NotificationId} for user {UserId}", notificationId, userId);
                return null;
            }
        }

        public async Task<bool> MarkAsReadAsync(int notificationId, int userId)
        {
            try
            {
                var notification = await _context.Notifications
                    .FirstOrDefaultAsync(n => n.Id == notificationId && n.UserId == userId);

                if (notification == null || notification.IsRead)
                    return false;

                notification.IsRead = true;
                notification.ReadAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error marking notification {NotificationId} as read for user {UserId}", notificationId, userId);
                return false;
            }
        }

        public async Task<bool> MarkAllAsReadAsync(int userId)
        {
            try
            {
                var unreadNotifications = await _context.Notifications
                    .Where(n => n.UserId == userId && !n.IsRead)
                    .ToListAsync();

                if (!unreadNotifications.Any())
                    return true;

                var now = DateTime.UtcNow;
                foreach (var notification in unreadNotifications)
                {
                    notification.IsRead = true;
                    notification.ReadAt = now;
                }

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error marking all notifications as read for user {UserId}", userId);
                return false;
            }
        }

        public async Task<bool> MarkMultipleAsReadAsync(List<int> notificationIds, int userId)
        {
            try
            {
                var notifications = await _context.Notifications
                    .Where(n => notificationIds.Contains(n.Id) && n.UserId == userId && !n.IsRead)
                    .ToListAsync();

                if (!notifications.Any())
                    return true;

                var now = DateTime.UtcNow;
                foreach (var notification in notifications)
                {
                    notification.IsRead = true;
                    notification.ReadAt = now;
                }

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error marking multiple notifications as read for user {UserId}", userId);
                return false;
            }
        }

        public async Task<bool> DeleteNotificationAsync(int notificationId, int userId)
        {
            try
            {
                var notification = await _context.Notifications
                    .FirstOrDefaultAsync(n => n.Id == notificationId && n.UserId == userId);

                if (notification == null)
                    return false;

                _context.Notifications.Remove(notification);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting notification {NotificationId} for user {UserId}", notificationId, userId);
                return false;
            }
        }

        public async Task<bool> DeleteAllReadAsync(int userId)
        {
            try
            {
                var readNotifications = await _context.Notifications
                    .Where(n => n.UserId == userId && n.IsRead)
                    .ToListAsync();

                if (!readNotifications.Any())
                    return true;

                _context.Notifications.RemoveRange(readNotifications);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting read notifications for user {UserId}", userId);
                return false;
            }
        }

        public async Task<bool> DeleteOldNotificationsAsync(int userId, int olderThanDays = 30)
        {
            try
            {
                var cutoffDate = DateTime.UtcNow.AddDays(-olderThanDays);
                var oldNotifications = await _context.Notifications
                    .Where(n => n.UserId == userId && n.CreatedAt < cutoffDate)
                    .ToListAsync();

                if (!oldNotifications.Any())
                    return true;

                _context.Notifications.RemoveRange(oldNotifications);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting old notifications for user {UserId}", userId);
                return false;
            }
        }

        public async Task<NotificationPreferencesDto> GetUserPreferencesAsync(int userId)
        {
            try
            {
                // For now, return default preferences. In a real app, this would be stored in DB
                return new NotificationPreferencesDto
                {
                    UserId = userId,
                    EmailNotifications = true,
                    PushNotifications = true,
                    AuctionNotifications = true,
                    MessageNotifications = true,
                    ProductNotifications = true,
                    CommunityNotifications = true,
                    SystemNotifications = true
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting notification preferences for user {UserId}", userId);
                throw;
            }
        }

        public async Task<bool> UpdateUserPreferencesAsync(int userId, NotificationPreferencesDto preferences)
        {
            try
            {
                // In a real implementation, this would update preferences in the database
                _logger.LogInformation("Updated notification preferences for user {UserId}", userId);
                await Task.CompletedTask;
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating notification preferences for user {UserId}", userId);
                return false;
            }
        }

        public async Task CreateSystemNotificationAsync(string title, string message, NotificationType type = NotificationType.General)
        {
            try
            {
                var allUserIds = await _context.Users
                    .Where(u => u.IsActive)
                    .Select(u => u.Id)
                    .ToListAsync();

                await CreateBulkNotificationAsync(allUserIds, title, message, type);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating system notification");
                throw;
            }
        }

        public async Task CreateRoleBasedNotificationAsync(string role, string title, string message, NotificationType type)
        {
            try
            {
                // Convert string role to UserRole enum
                if (Enum.TryParse<UserRole>(role, true, out var userRole))
                {
                    var userIds = await _context.Users
                        .Where(u => u.Role == userRole && u.IsActive)
                        .Select(u => u.Id)
                        .ToListAsync();

                    await CreateBulkNotificationAsync(userIds, title, message, type);
                }
                else
                {
                    _logger.LogWarning("Invalid role specified: {Role}", role);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating role-based notification for role {Role}", role);
                throw;
            }
        }

        public async Task NotifyProductApprovalAsync(int productId, bool isApproved, string? adminNotes = null)
        {
            try
            {
                var product = await _context.Products
                    .Include(p => p.Seller)
                    .FirstOrDefaultAsync(p => p.Id == productId);

                if (product == null) return;

                var title = isApproved ? "Product Approved" : "Product Rejected";
                var message = isApproved 
                    ? $"Your product '{product.Title}' has been approved and is now live."
                    : $"Your product '{product.Title}' has been rejected. {adminNotes}";

                var type = isApproved ? NotificationType.ProductApproved : NotificationType.ProductRejected;

                await CreateNotificationAsync(
                    product.SellerId, 
                    title, 
                    message, 
                    type,
                    productId,
                    "Product",
                    $"/products/{productId}"
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending product approval notification for product {ProductId}", productId);
            }
        }

        public async Task NotifyAuctionStartedAsync(int auctionId)
        {
            try
            {
                // TODO: Implement when auction models are fully configured
                await Task.CompletedTask;
                _logger.LogInformation("Auction started notification for auction {AuctionId}", auctionId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending auction started notification for auction {AuctionId}", auctionId);
            }
        }

        public async Task NotifyAuctionEndingAsync(int auctionId, int hoursRemaining = 1)
        {
            try
            {
                // TODO: Implement when auction models are fully configured
                await Task.CompletedTask;
                _logger.LogInformation("Auction ending notification for auction {AuctionId}", auctionId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending auction ending notification for auction {AuctionId}", auctionId);
            }
        }

        public async Task NotifyBidPlacedAsync(int auctionId, int bidderId, decimal bidAmount)
        {
            try
            {
                // TODO: Implement when auction models are fully configured
                await Task.CompletedTask;
                _logger.LogInformation("Bid placed notification for auction {AuctionId}", auctionId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending bid placed notification for auction {AuctionId}", auctionId);
            }
        }

        public async Task NotifyNewMessageAsync(int receiverId, int senderId, string senderName)
        {
            try
            {
                await CreateNotificationAsync(
                    receiverId,
                    "New Message",
                    $"You have a new message from {senderName}",
                    NotificationType.NewMessage,
                    senderId,
                    "Message",
                    "/messages"
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending new message notification");
            }
        }

        public async Task NotifySupportTicketUpdateAsync(int ticketId, string status)
        {
            try
            {
                var ticket = await _context.SupportTickets
                    .Include(t => t.User)
                    .FirstOrDefaultAsync(t => t.Id == ticketId);

                if (ticket == null) return;

                await CreateNotificationAsync(
                    ticket.UserId,
                    "Support Ticket Updated",
                    $"Your support ticket '{ticket.Subject}' status has been updated to: {status}",
                    NotificationType.SupportTicketUpdate,
                    ticketId,
                    "SupportTicket",
                    $"/support/tickets/{ticketId}"
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending support ticket update notification for ticket {TicketId}", ticketId);
            }
        }

        public async Task NotifyCommunityInteractionAsync(int postId, int actorId, string actorName, string actionType)
        {
            try
            {
                // TODO: Implement when community models are fully configured
                await Task.CompletedTask;
                _logger.LogInformation("Community interaction notification for post {PostId}", postId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending community interaction notification for post {PostId}", postId);
            }
        }

        public async Task SendRealTimeNotificationAsync(int userId, NotificationDto notification)
        {
            try
            {
                await _hubContext.Clients.User(userId.ToString())
                    .SendAsync("ReceiveNotification", notification);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending real-time notification to user {UserId}", userId);
            }
        }

        public async Task SendBroadcastNotificationAsync(string title, string message, NotificationType type)
        {
            try
            {
                var notification = new NotificationDto
                {
                    Id = 0,
                    Title = title,
                    Message = message,
                    Type = type,
                    IsRead = false,
                    CreatedAt = DateTime.UtcNow,
                    UserId = 0
                };

                await _hubContext.Clients.All.SendAsync("ReceiveBroadcast", notification);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending broadcast notification");
            }
        }
    }
}