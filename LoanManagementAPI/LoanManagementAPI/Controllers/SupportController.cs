using Microsoft.AspNetCore.Mvc;
using LoanManagement.BusinessLogic.Interfaces;
using LoanManagement.BusinessLogic.DTOs.Request;
using LoanManagement.BusinessLogic.DTOs.Response;
using LoanManagement.BusinessLogic.DTOs.Common;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using LoanManagement.DataAccess.Interfaces;
using System.Security.Claims;
using Microsoft.AspNetCore.SignalR;
using LoanManagementAPI.Hubs;

namespace LoanManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    public class SupportController : BaseController
    {
        private readonly ISupportService _supportService;
        private readonly ISupportTicketRepository _ticketRepository;
        private readonly IHubContext<NotificationHub> _hubContext;

        public SupportController(ISupportService supportService, ISupportTicketRepository ticketRepository, IHubContext<NotificationHub> hubContext, IMapper mapper) : base(mapper)
        {
            _supportService = supportService;
            _ticketRepository = ticketRepository;
            _hubContext = hubContext;
        }

        [HttpPost("ticket")]
        [Authorize(Roles = "Customer")]
        public async Task<ActionResult<SupportTicketResponseDto>> CreateTicket(SupportTicketRequestDto ticketDto)
        {
            var mappedDto = _mapper.Map<SupportTicketDto>(ticketDto);
            var ticket = await _supportService.CreateTicketAsync(ticketDto.UserId, mappedDto);
            var response = _mapper.Map<SupportTicketResponseDto>(ticket);
            return CreatedAtAction(nameof(GetTicketById), new { id = ticket.TicketId }, response);
        }

        [HttpPost("resolve")]
        [Authorize(Roles = "Admin,LoanOfficer")]
        public async Task<IActionResult> ResolveTicket([FromBody] ResolveTicketRequest request)
        {
            var ticket = await _ticketRepository.GetByIdAsync(request.TicketId);
            if (ticket == null) return NotFound();

            ticket.Status = LoanManagement.DataAccess.Models.Enums.TicketStatus.Closed;
            ticket.ResolvedAt = DateTime.UtcNow;
            await _ticketRepository.UpdateAsync(ticket);

            await _hubContext.Clients.All.SendAsync("TicketUpdated", "Your support ticket has been resolved");
            
            return Ok();
        }

        [HttpGet("ticket")]
        [Authorize(Roles = "Admin,LoanOfficer,Customer")]
        public async Task<ActionResult<SupportTicketResponseDto>> GetTicketById([FromBody] GenericArgument arg)
        {
            if (arg == null || string.IsNullOrEmpty(arg.argument))
                return BadRequest("Ticket ID is required.");

            if (!int.TryParse(arg.argument, out int id))
                return BadRequest("Invalid Ticket ID format.");

            var ticket = await _supportService.GetTicketByIdAsync(id);
            if (ticket == null) return NotFound("Ticket not found.");
            
            var response = _mapper.Map<SupportTicketResponseDto>(ticket);
            return Ok(response);
        }

        [HttpGet("user-tickets")]
        [Authorize(Roles = "Admin,LoanOfficer,Customer")]
        public async Task<ActionResult<IEnumerable<SupportTicketResponseDto>>> GetUserTickets([FromBody] GenericArgument arg)
        {
            if (arg == null || string.IsNullOrEmpty(arg.argument))
                return BadRequest("User ID is required.");

            if (!int.TryParse(arg.argument, out int userId))
                return BadRequest("Invalid User ID format.");

            var tickets = await _supportService.GetUserTicketsAsync(userId);
            var response = _mapper.Map<IEnumerable<SupportTicketResponseDto>>(tickets);
            return Ok(response);
        }

        [HttpGet("tickets/open")]
        [Authorize(Roles = "Admin,LoanOfficer")]
        public async Task<ActionResult<IEnumerable<SupportTicketResponseDto>>> GetOpenTickets()
        {
            var tickets = await _supportService.GetOpenTicketsAsync();
            var response = _mapper.Map<IEnumerable<SupportTicketResponseDto>>(tickets);
            return Ok(response);
        }

        [HttpGet("all")]
        [Authorize(Roles = "Admin,LoanOfficer")]
        public async Task<IActionResult> GetAllTickets()
        {
            var tickets = await _ticketRepository.GetAllAsync();
            var result = tickets.Select(t => new
            {
                t.TicketId,
                t.Subject,
                t.Message,
                Status = t.Status.ToString(),
                t.CreatedAt,
                t.Response,
                userName = t.User != null ? $"{t.User.FirstName} {t.User.LastName}" : "Unknown"
            });
            return Ok(result);
        }

        [HttpPost("respond")]
        [Authorize(Roles = "Admin,LoanOfficer")]
        public async Task<IActionResult> RespondToTicket([FromBody] RespondToTicketRequest request)
        {
            var ticket = await _ticketRepository.GetByIdAsync(request.TicketId);
            if (ticket == null) return NotFound();

            ticket.Response = request.Response;
            ticket.Status = LoanManagement.DataAccess.Models.Enums.TicketStatus.InProgress;
            await _ticketRepository.UpdateAsync(ticket);

            await _hubContext.Clients.All.SendAsync("TicketUpdated", "Your support ticket has been updated");

            return Ok();
        }

        [HttpPost("create")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> CreateTicket([FromBody] CreateTicketRequest request)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var ticket = new LoanManagement.DataAccess.Models.SupportTicket
                {
                    UserId = userId,
                    Subject = request.Subject,
                    Message = request.Message,
                    Status = LoanManagement.DataAccess.Models.Enums.TicketStatus.Open,
                    CreatedAt = DateTime.UtcNow
                };
                await _ticketRepository.AddAsync(ticket);
                
                await _hubContext.Clients.All.SendAsync("TicketUpdated", "New support ticket created");
                
                return Ok(new { message = "Ticket created" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpGet("my-tickets")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> GetMyTickets()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var tickets = await _ticketRepository.GetByUserIdAsync(userId);
            var result = tickets.Select(t => new
            {
                t.TicketId,
                t.Subject,
                t.Message,
                Status = t.Status.ToString(),
                t.CreatedAt,
                t.Response
            });
            return Ok(result);
        }
    }

    public class RespondToTicketRequest
    {
        public int TicketId { get; set; }
        public string Response { get; set; } = string.Empty;
    }

    public class ResolveTicketRequest
    {
        public int TicketId { get; set; }
    }

    public class CreateTicketRequest
    {
        public string Subject { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }
}