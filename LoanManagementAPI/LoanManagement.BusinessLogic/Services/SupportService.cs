using AutoMapper;
using LoanManagement.BusinessLogic.Interfaces;
using LoanManagement.DataAccess.Interfaces;
using LoanManagement.DataAccess.Models;
using LoanManagement.DataAccess.Models.Enums;
using LoanManagement.BusinessLogic.DTOs.Request;

namespace LoanManagement.BusinessLogic.Services
{
    public class SupportService : ISupportService
    {
        private readonly ISupportTicketRepository _supportRepository;
        private readonly IMapper _mapper;

        public SupportService(ISupportTicketRepository supportRepository, IMapper mapper)
        {
            _supportRepository = supportRepository;
            _mapper = mapper;
        }

        public async Task<SupportTicket> CreateTicketAsync(int userId, SupportTicketDto ticketDto)
        {
            var ticket = _mapper.Map<SupportTicket>(ticketDto);
            ticket.UserId = userId;
            return await _supportRepository.AddAsync(ticket);
        }

        public async Task<SupportTicket> CreateTicketAsync(int userId, string subject, string message)
        {
            var ticket = new SupportTicket
            {
                UserId = userId,
                Subject = subject,
                Message = message
            };

            return await _supportRepository.AddAsync(ticket);
        }

        public async Task<bool> UpdateTicketStatusAsync(int ticketId, string status)
        {
            var ticket = await _supportRepository.GetByIdAsync(ticketId);
            if (ticket == null) return false;

            ticket.Status = Enum.Parse<TicketStatus>(status);
            await _supportRepository.UpdateAsync(ticket);
            return true;
        }

        public async Task<bool> ResolveTicketAsync(int ticketId)
        {
            var ticket = await _supportRepository.GetByIdAsync(ticketId);
            if (ticket == null) return false;

            ticket.Status = TicketStatus.Closed;
            await _supportRepository.UpdateAsync(ticket);
            return true;
        }

        public async Task<IEnumerable<SupportTicket>> GetUserTicketsAsync(int userId)
        {
            return await _supportRepository.GetByUserIdAsync(userId);
        }

        public async Task<IEnumerable<SupportTicket>> GetOpenTicketsAsync()
        {
            return await _supportRepository.GetOpenTicketsAsync();
        }

        public async Task<SupportTicket?> GetTicketByIdAsync(int ticketId)
        {
            return await _supportRepository.GetByIdAsync(ticketId);
        }
    }
}