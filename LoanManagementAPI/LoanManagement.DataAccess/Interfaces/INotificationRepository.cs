using LoanManagement.DataAccess.Models;
using System.Linq.Expressions;

namespace LoanManagement.DataAccess.Interfaces
{
    public interface INotificationRepository
    {
        Task<Notification?> GetByIdAsync(int id);
        Task<IEnumerable<Notification>> GetAllAsync();
        Task<IEnumerable<Notification>> FindAsync(Expression<Func<Notification, bool>> predicate);
        Task<Notification> AddAsync(Notification entity);
        Task UpdateAsync(Notification entity);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<IEnumerable<Notification>> GetByUserIdAsync(int userId);
        Task<IEnumerable<Notification>> GetUnreadByUserIdAsync(int userId);
        Task MarkAsReadAsync(int notificationId);
    }
}