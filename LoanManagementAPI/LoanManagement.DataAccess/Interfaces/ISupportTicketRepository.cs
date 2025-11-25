using LoanManagement.DataAccess.Models;
using LoanManagement.DataAccess.Models.Enums;
using System.Linq.Expressions;

namespace LoanManagement.DataAccess.Interfaces
{
    public interface ISupportTicketRepository
    {
        Task<SupportTicket?> GetByIdAsync(int id);
        Task<IEnumerable<SupportTicket>> GetAllAsync();
        Task<IEnumerable<SupportTicket>> FindAsync(Expression<Func<SupportTicket, bool>> predicate);
        Task<SupportTicket> AddAsync(SupportTicket entity);
        Task UpdateAsync(SupportTicket entity);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<IEnumerable<SupportTicket>> GetByUserIdAsync(int userId);
        Task<IEnumerable<SupportTicket>> GetByStatusAsync(TicketStatus status);
        Task<IEnumerable<SupportTicket>> GetOpenTicketsAsync();
    }
}