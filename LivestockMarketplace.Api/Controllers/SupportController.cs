using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using LivestockMarketplace.Api.Services;
using LivestockMarketplace.Api.DTOs;

namespace LivestockMarketplace.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class SupportController : ControllerBase
    {
        private readonly ISupportService _supportService;

        public SupportController(ISupportService supportService)
        {
            _supportService = supportService;
        }

        [HttpPost("tickets")]
        public async Task<ActionResult<SupportTicketDto>> CreateTicket([FromBody] SupportTicketCreateDto createDto)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var ticket = await _supportService.CreateTicketAsync(userId, createDto);

                if (ticket == null)
                {
                    return BadRequest(new { message = "Failed to create support ticket" });
                }

                return Ok(ticket);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        [HttpGet("tickets")]
        public async Task<ActionResult<IEnumerable<SupportTicketDto>>> GetUserTickets()
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var tickets = await _supportService.GetUserTicketsAsync(userId);
                return Ok(tickets);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        [HttpGet("tickets/{ticketId}")]
        public async Task<ActionResult<SupportTicketDto>> GetTicket(int ticketId)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var userRole = User.FindFirst(ClaimTypes.Role)?.Value;

                // Admin can see all tickets, users can only see their own
                var ticket = await _supportService.GetTicketByIdAsync(ticketId, 
                    userRole == "Admin" ? null : userId);

                if (ticket == null)
                {
                    return NotFound(new { message = "Ticket not found" });
                }

                return Ok(ticket);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        [HttpPost("tickets/{ticketId}/messages")]
        public async Task<ActionResult<SupportMessageDto>> AddMessage(int ticketId, [FromBody] SupportMessageCreateDto messageDto)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var message = await _supportService.AddMessageAsync(ticketId, userId, messageDto);

                if (message == null)
                {
                    return BadRequest(new { message = "Failed to add message or unauthorized" });
                }

                return Ok(message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        // Admin only endpoints
        [HttpGet("admin/tickets")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<SupportTicketDto>>> GetAllTickets()
        {
            try
            {
                var tickets = await _supportService.GetAllTicketsAsync();
                return Ok(tickets);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        [HttpGet("admin/tickets/type/{ticketType}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<SupportTicketDto>>> GetTicketsByType(int ticketType)
        {
            try
            {
                var tickets = await _supportService.GetTicketsByTypeAsync(ticketType);
                return Ok(tickets);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        [HttpGet("admin/tickets/assigned")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<SupportTicketDto>>> GetAssignedTickets()
        {
            try
            {
                var adminId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var tickets = await _supportService.GetAssignedTicketsAsync(adminId);
                return Ok(tickets);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        [HttpPut("admin/tickets/{ticketId}/status")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> UpdateTicketStatus(int ticketId, [FromBody] TicketStatusUpdateDto statusDto)
        {
            try
            {
                var result = await _supportService.UpdateTicketStatusAsync(ticketId, statusDto.Status);

                if (!result)
                {
                    return NotFound(new { message = "Ticket not found" });
                }

                return Ok(new { message = "Ticket status updated successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        [HttpPut("admin/tickets/{ticketId}/assign")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> AssignTicket(int ticketId, [FromBody] TicketAssignmentDto assignmentDto)
        {
            try
            {
                var result = await _supportService.AssignTicketAsync(ticketId, assignmentDto.AssignedToId);

                if (!result)
                {
                    return BadRequest(new { message = "Failed to assign ticket or invalid assignment" });
                }

                return Ok(new { message = "Ticket assigned successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        // Specific endpoint for buying advice tickets
        [HttpGet("buying-advice")]
        public async Task<ActionResult<IEnumerable<SupportTicketDto>>> GetBuyingAdviceTickets()
        {
            try
            {
                var userRole = User.FindFirst(ClaimTypes.Role)?.Value;

                if (userRole == "Admin")
                {
                    // Admin can see all buying advice tickets
                    var allTickets = await _supportService.GetTicketsByTypeAsync(1); // BuyingAdvice = 1
                    return Ok(allTickets);
                }
                else
                {
                    // Regular users can only see their own buying advice tickets
                    var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                    var userTickets = await _supportService.GetUserTicketsAsync(userId);
                    var buyingAdviceTickets = userTickets.Where(t => t.Type == "BuyingAdvice");
                    return Ok(buyingAdviceTickets);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }
    }
}