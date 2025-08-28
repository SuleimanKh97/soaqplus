using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;
using LivestockMarketplace.Api.Services;
using LivestockMarketplace.Api.DTOs;
using LivestockMarketplace.Api.Hubs;

namespace LivestockMarketplace.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ChatController : ControllerBase
    {
        private readonly IChatService _chatService;
        private readonly IHubContext<ChatHub> _hubContext;

        public ChatController(IChatService chatService, IHubContext<ChatHub> hubContext)
        {
            _chatService = chatService;
            _hubContext = hubContext;
        }

        [HttpPost("send")]
        public async Task<ActionResult<ChatDto>> SendMessage([FromBody] ChatMessageDto messageDto)
        {
            try
            {
                var senderId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var chat = await _chatService.SendMessageAsync(senderId, messageDto);
                
                if (chat == null)
                {
                    return BadRequest(new { message = "Failed to send message" });
                }

                // Send real-time notification via SignalR
                await _hubContext.Clients.Group($"user_{messageDto.ReceiverId}")
                    .SendAsync("ReceiveMessage", chat);

                return Ok(chat);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        [HttpGet("conversations")]
        public async Task<ActionResult<IEnumerable<ChatListDto>>> GetConversations()
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var conversations = await _chatService.GetUserConversationsAsync(userId);
                return Ok(conversations);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        [HttpGet("conversation/{otherUserId}")]
        public async Task<ActionResult<IEnumerable<ChatDto>>> GetConversation(int otherUserId)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var messages = await _chatService.GetConversationAsync(userId, otherUserId);
                return Ok(messages);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        [HttpPost("mark-read/{messageId}")]
        public async Task<ActionResult> MarkMessageAsRead(int messageId)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var result = await _chatService.MarkMessageAsReadAsync(messageId, userId);
                
                if (!result)
                {
                    return NotFound(new { message = "Message not found or unauthorized" });
                }

                return Ok(new { message = "Message marked as read" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        [HttpGet("unread-count")]
        public async Task<ActionResult<int>> GetUnreadCount()
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var count = await _chatService.GetUnreadMessageCountAsync(userId);
                return Ok(count);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }
    }
}