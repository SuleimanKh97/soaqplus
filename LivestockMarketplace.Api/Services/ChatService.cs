using Microsoft.EntityFrameworkCore;
using AutoMapper;
using LivestockMarketplace.Api.Data;
using LivestockMarketplace.Api.Models;
using LivestockMarketplace.Api.DTOs;

namespace LivestockMarketplace.Api.Services
{
    public class ChatService : IChatService
    {
        private readonly LivestockMarketplaceContext _context;
        private readonly IMapper _mapper;

        public ChatService(LivestockMarketplaceContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<ChatDto?> SendMessageAsync(int senderId, ChatMessageDto messageDto)
        {
            try
            {
                // Validate sender and receiver exist
                var sender = await _context.Users.FindAsync(senderId);
                var receiver = await _context.Users.FindAsync(messageDto.ReceiverId);

                if (sender == null || receiver == null)
                {
                    return null;
                }

                // Validate product if provided
                Product? product = null;
                if (messageDto.ProductId.HasValue)
                {
                    product = await _context.Products.FindAsync(messageDto.ProductId.Value);
                    if (product == null)
                    {
                        return null;
                    }
                }

                var chat = new Chat
                {
                    Message = messageDto.Message,
                    SenderId = senderId,
                    ReceiverId = messageDto.ReceiverId,
                    ProductId = messageDto.ProductId,
                    Type = (ChatType)messageDto.Type,
                    IsRead = false,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Chats.Add(chat);
                await _context.SaveChangesAsync();

                // Load the chat with navigation properties
                var savedChat = await _context.Chats
                    .Include(c => c.Sender)
                    .Include(c => c.Receiver)
                    .Include(c => c.Product)
                    .FirstOrDefaultAsync(c => c.Id == chat.Id);

                return _mapper.Map<ChatDto>(savedChat);
            }
            catch
            {
                return null;
            }
        }

        public async Task<IEnumerable<ChatListDto>> GetUserConversationsAsync(int userId)
        {
            try
            {
                var conversations = await _context.Chats
                    .Where(c => c.SenderId == userId || c.ReceiverId == userId)
                    .GroupBy(c => c.SenderId == userId ? c.ReceiverId : c.SenderId)
                    .Select(g => new
                    {
                        ParticipantId = g.Key,
                        LastMessage = g.OrderByDescending(c => c.CreatedAt).First(),
                        UnreadCount = g.Count(c => c.ReceiverId == userId && !c.IsRead)
                    })
                    .ToListAsync();

                var result = new List<ChatListDto>();

                foreach (var conv in conversations)
                {
                    var participant = await _context.Users.FindAsync(conv.ParticipantId);
                    if (participant != null)
                    {
                        result.Add(new ChatListDto
                        {
                            ParticipantId = conv.ParticipantId,
                            ParticipantName = $"{participant.FirstName} {participant.LastName}",
                            LastMessage = conv.LastMessage.Message,
                            LastMessageTime = conv.LastMessage.CreatedAt,
                            UnreadCount = conv.UnreadCount
                        });
                    }
                }

                return result.OrderByDescending(r => r.LastMessageTime);
            }
            catch
            {
                return new List<ChatListDto>();
            }
        }

        public async Task<IEnumerable<ChatDto>> GetConversationAsync(int userId, int otherUserId)
        {
            try
            {
                var messages = await _context.Chats
                    .Where(c => (c.SenderId == userId && c.ReceiverId == otherUserId) ||
                                (c.SenderId == otherUserId && c.ReceiverId == userId))
                    .Include(c => c.Sender)
                    .Include(c => c.Receiver)
                    .Include(c => c.Product)
                    .OrderBy(c => c.CreatedAt)
                    .ToListAsync();

                return _mapper.Map<IEnumerable<ChatDto>>(messages);
            }
            catch
            {
                return new List<ChatDto>();
            }
        }

        public async Task<bool> MarkMessageAsReadAsync(int messageId, int userId)
        {
            try
            {
                var message = await _context.Chats
                    .FirstOrDefaultAsync(c => c.Id == messageId && c.ReceiverId == userId);

                if (message == null)
                {
                    return false;
                }

                message.IsRead = true;
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<int> GetUnreadMessageCountAsync(int userId)
        {
            try
            {
                return await _context.Chats
                    .CountAsync(c => c.ReceiverId == userId && !c.IsRead);
            }
            catch
            {
                return 0;
            }
        }

        public async Task<bool> MarkConversationAsReadAsync(int userId, int otherUserId)
        {
            try
            {
                var unreadMessages = await _context.Chats
                    .Where(c => c.SenderId == otherUserId && c.ReceiverId == userId && !c.IsRead)
                    .ToListAsync();

                foreach (var message in unreadMessages)
                {
                    message.IsRead = true;
                }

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