using LoanManagement.DataAccess.Models;
using System.Linq.Expressions;

namespace LoanManagement.DataAccess.Interfaces
{
    public interface IAuditLogRepository
    {
        Task<AuditLog?> GetByIdAsync(int id);
        Task<IEnumerable<AuditLog>> GetAllAsync();
        Task<IEnumerable<AuditLog>> FindAsync(Expression<Func<AuditLog, bool>> predicate);
        Task<AuditLog> AddAsync(AuditLog entity);
        Task UpdateAsync(AuditLog entity);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<IEnumerable<AuditLog>> GetByUserIdAsync(int userId);
        Task<IEnumerable<AuditLog>> GetByActionTypeAsync(string actionType);
        Task<IEnumerable<AuditLog>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);
    }
}