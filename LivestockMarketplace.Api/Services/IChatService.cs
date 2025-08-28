using LivestockMarketplace.Api.DTOs;

namespace LivestockMarketplace.Api.Services
{
    public interface IChatService
    {
        Task<ChatDto?> SendMessageAsync(int senderId, ChatMessageDto messageDto);
        Task<IEnumerable<ChatListDto>> GetUserConversationsAsync(int userId);
        Task<IEnumerable<ChatDto>> GetConversationAsync(int userId, int otherUserId);
        Task<bool> MarkMessageAsReadAsync(int messageId, int userId);
        Task<int> GetUnreadMessageCountAsync(int userId);
        Task<bool> MarkConversationAsReadAsync(int userId, int otherUserId);
    }
}