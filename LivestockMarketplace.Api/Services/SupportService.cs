using Microsoft.EntityFrameworkCore;
using AutoMapper;
using LivestockMarketplace.Api.Data;
using LivestockMarketplace.Api.Models;
using LivestockMarketplace.Api.DTOs;

namespace LivestockMarketplace.Api.Services
{
    public class SupportService : ISupportService
    {
        private readonly LivestockMarketplaceContext _context;
        private readonly IMapper _mapper;

        public SupportService(LivestockMarketplaceContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<SupportTicketDto?> CreateTicketAsync(int userId, SupportTicketCreateDto createDto)
        {
            try
            {
                var user = await _context.Users.FindAsync(userId);
                if (user == null)
                {
                    return null;
                }

                var ticket = _mapper.Map<SupportTicket>(createDto);
                ticket.UserId = userId;
                ticket.CreatedAt = DateTime.UtcNow;

                _context.SupportTickets.Add(ticket);
                await _context.SaveChangesAsync();

                // Load the ticket with navigation properties
                var savedTicket = await _context.SupportTickets
                    .Include(t => t.User)
                    .Include(t => t.AssignedTo)
                    .Include(t => t.Messages)
                        .ThenInclude(m => m.Sender)
                    .FirstOrDefaultAsync(t => t.Id == ticket.Id);

                return _mapper.Map<SupportTicketDto>(savedTicket);
            }
            catch
            {
                return null;
            }
        }

        public async Task<IEnumerable<SupportTicketDto>> GetUserTicketsAsync(int userId)
        {
            try
            {
                var tickets = await _context.SupportTickets
                    .Include(t => t.User)
                    .Include(t => t.AssignedTo)
                    .Include(t => t.Messages)
                        .ThenInclude(m => m.Sender)
                    .Where(t => t.UserId == userId)
                    .OrderByDescending(t => t.CreatedAt)
                    .ToListAsync();

                return _mapper.Map<IEnumerable<SupportTicketDto>>(tickets);
            }
            catch
            {
                return new List<SupportTicketDto>();
            }
        }

        public async Task<IEnumerable<SupportTicketDto>> GetAllTicketsAsync()
        {
            try
            {
                var tickets = await _context.SupportTickets
                    .Include(t => t.User)
                    .Include(t => t.AssignedTo)
                    .Include(t => t.Messages)
                        .ThenInclude(m => m.Sender)
                    .OrderByDescending(t => t.CreatedAt)
                    .ToListAsync();

                return _mapper.Map<IEnumerable<SupportTicketDto>>(tickets);
            }
            catch
            {
                return new List<SupportTicketDto>();
            }
        }

        public async Task<SupportTicketDto?> GetTicketByIdAsync(int ticketId, int? userId = null)
        {
            try
            {
                var query = _context.SupportTickets
                    .Include(t => t.User)
                    .Include(t => t.AssignedTo)
                    .Include(t => t.Messages)
                        .ThenInclude(m => m.Sender)
                    .Where(t => t.Id == ticketId);

                // If userId is provided, ensure the user can only access their own tickets
                if (userId.HasValue)
                {
                    query = query.Where(t => t.UserId == userId.Value);
                }

                var ticket = await query.FirstOrDefaultAsync();
                return ticket != null ? _mapper.Map<SupportTicketDto>(ticket) : null;
            }
            catch
            {
                return null;
            }
        }

        public async Task<SupportMessageDto?> AddMessageAsync(int ticketId, int senderId, SupportMessageCreateDto messageDto)
        {
            try
            {
                var ticket = await _context.SupportTickets.FindAsync(ticketId);
                var sender = await _context.Users.FindAsync(senderId);

                if (ticket == null || sender == null)
                {
                    return null;
                }

                // Check if user has permission to add message to this ticket
                if (ticket.UserId != senderId && sender.Role != UserRole.Admin)
                {
                    return null;
                }

                var message = _mapper.Map<SupportMessage>(messageDto);
                message.TicketId = ticketId;
                message.SenderId = senderId;
                message.IsFromUser = sender.Role != UserRole.Admin;
                message.CreatedAt = DateTime.UtcNow;

                _context.SupportMessages.Add(message);

                // Update ticket's UpdatedAt timestamp
                ticket.UpdatedAt = DateTime.UtcNow;

                // If message is from admin and ticket was open, mark as in progress
                if (sender.Role == UserRole.Admin && ticket.Status == TicketStatus.Open)
                {
                    ticket.Status = TicketStatus.InProgress;
                }

                await _context.SaveChangesAsync();

                // Load the message with navigation properties
                var savedMessage = await _context.SupportMessages
                    .Include(m => m.Sender)
                    .FirstOrDefaultAsync(m => m.Id == message.Id);

                return _mapper.Map<SupportMessageDto>(savedMessage);
            }
            catch
            {
                return null;
            }
        }

        public async Task<bool> UpdateTicketStatusAsync(int ticketId, int status)
        {
            try
            {
                var ticket = await _context.SupportTickets.FindAsync(ticketId);
                if (ticket == null)
                {
                    return false;
                }

                ticket.Status = (TicketStatus)status;
                ticket.UpdatedAt = DateTime.UtcNow;

                if (status == (int)TicketStatus.Resolved || status == (int)TicketStatus.Closed)
                {
                    ticket.ResolvedAt = DateTime.UtcNow;
                }

                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> AssignTicketAsync(int ticketId, int assignedToId)
        {
            try
            {
                var ticket = await _context.SupportTickets.FindAsync(ticketId);
                var assignedUser = await _context.Users.FindAsync(assignedToId);

                if (ticket == null || assignedUser == null || assignedUser.Role != UserRole.Admin)
                {
                    return false;
                }

                ticket.AssignedToId = assignedToId;
                ticket.UpdatedAt = DateTime.UtcNow;

                // If ticket was open, mark as in progress
                if (ticket.Status == TicketStatus.Open)
                {
                    ticket.Status = TicketStatus.InProgress;
                }

                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<IEnumerable<SupportTicketDto>> GetTicketsByTypeAsync(int ticketType)
        {
            try
            {
                var tickets = await _context.SupportTickets
                    .Include(t => t.User)
                    .Include(t => t.AssignedTo)
                    .Include(t => t.Messages)
                        .ThenInclude(m => m.Sender)
                    .Where(t => (int)t.Type == ticketType)
                    .OrderByDescending(t => t.CreatedAt)
                    .ToListAsync();

                return _mapper.Map<IEnumerable<SupportTicketDto>>(tickets);
            }
            catch
            {
                return new List<SupportTicketDto>();
            }
        }

        public async Task<IEnumerable<SupportTicketDto>> GetAssignedTicketsAsync(int assignedToId)
        {
            try
            {
                var tickets = await _context.SupportTickets
                    .Include(t => t.User)
                    .Include(t => t.AssignedTo)
                    .Include(t => t.Messages)
                        .ThenInclude(m => m.Sender)
                    .Where(t => t.AssignedToId == assignedToId)
                    .OrderByDescending(t => t.CreatedAt)
                    .ToListAsync();

                return _mapper.Map<IEnumerable<SupportTicketDto>>(tickets);
            }
            catch
            {
                return new List<SupportTicketDto>();
            }
        }
    }
}