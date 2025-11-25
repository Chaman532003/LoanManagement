using LoanManagement.DataAccess.Models;
using LoanManagement.BusinessLogic.DTOs.Request;

namespace LoanManagement.BusinessLogic.Interfaces
{
    public interface ISupportService
    {
        Task<SupportTicket> CreateTicketAsync(int userId, SupportTicketDto ticketDto);
        Task<SupportTicket> CreateTicketAsync(int userId, string subject, string message);
        Task<bool> UpdateTicketStatusAsync(int ticketId, string status);
        Task<bool> ResolveTicketAsync(int ticketId);
        Task<IEnumerable<SupportTicket>> GetUserTicketsAsync(int userId);
        Task<IEnumerable<SupportTicket>> GetOpenTicketsAsync();
        Task<SupportTicket?> GetTicketByIdAsync(int ticketId);
    }
}