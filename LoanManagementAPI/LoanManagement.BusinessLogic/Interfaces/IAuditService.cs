using LoanManagement.DataAccess.Models;

namespace LoanManagement.BusinessLogic.Interfaces
{
    public interface IAuditService
    {
        Task LogActionAsync(string actionType, int performedBy, string description);
        Task<IEnumerable<AuditLog>> GetAuditLogsAsync(DateTime? startDate = null, DateTime? endDate = null);
        Task<IEnumerable<AuditLog>> GetUserAuditLogsAsync(int userId);
        Task<IEnumerable<AuditLog>> GetActionAuditLogsAsync(string actionType);
    }
}