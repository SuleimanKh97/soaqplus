using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace LivestockMarketplace.Api.Hubs
{
    [Authorize]
    public class ChatHub : Hub
    {
        public async Task JoinUserGroup(string userId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"user_{userId}");
        }

        public async Task LeaveUserGroup(string userId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"user_{userId}");
        }

        public async Task SendMessage(string receiverId, string message)
        {
            var senderId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var senderName = Context.User?.FindFirst(ClaimTypes.Name)?.Value;

            if (senderId != null)
            {
                await Clients.Group($"user_{receiverId}").SendAsync("ReceiveMessage", new
                {
                    SenderId = senderId,
                    SenderName = senderName,
                    Message = message,
                    Timestamp = DateTime.UtcNow
                });
            }
        }

        public async Task SendTyping(string receiverId, bool isTyping)
        {
            var senderId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            
            if (senderId != null)
            {
                await Clients.Group($"user_{receiverId}").SendAsync("UserTyping", new
                {
                    UserId = senderId,
                    IsTyping = isTyping
                });
            }
        }

        public override async Task OnConnectedAsync()
        {
            var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId != null)
            {
                await JoinUserGroup(userId);
            }
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId != null)
            {
                await LeaveUserGroup(userId);
            }
            await base.OnDisconnectedAsync(exception);
        }
    }
}