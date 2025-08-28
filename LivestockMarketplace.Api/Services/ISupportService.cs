using LivestockMarketplace.Api.DTOs;

namespace LivestockMarketplace.Api.Services
{
    public interface ISupportService
    {
        Task<SupportTicketDto?> CreateTicketAsync(int userId, SupportTicketCreateDto createDto);
        Task<IEnumerable<SupportTicketDto>> GetUserTicketsAsync(int userId);
        Task<IEnumerable<SupportTicketDto>> GetAllTicketsAsync();
        Task<SupportTicketDto?> GetTicketByIdAsync(int ticketId, int? userId = null);
        Task<SupportMessageDto?> AddMessageAsync(int ticketId, int senderId, SupportMessageCreateDto messageDto);
        Task<bool> UpdateTicketStatusAsync(int ticketId, int status);
        Task<bool> AssignTicketAsync(int ticketId, int assignedToId);
        Task<IEnumerable<SupportTicketDto>> GetTicketsByTypeAsync(int ticketType);
        Task<IEnumerable<SupportTicketDto>> GetAssignedTicketsAsync(int assignedToId);
    }
}