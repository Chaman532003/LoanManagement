using LoanManagement.DataAccess.Models;

namespace LoanManagement.BusinessLogic.Interfaces
{
    public interface INotificationService
    {
        Task SendNotificationAsync(int userId, string message);
        Task<IEnumerable<Notification>> GetUserNotificationsAsync(int userId);
        Task<IEnumerable<Notification>> GetUnreadNotificationsAsync(int userId);
        Task<bool> MarkAsReadAsync(int notificationId);
        Task SendPaymentReminderAsync(int userId, EMISchedule emi);
        Task SendLoanApprovalNotificationAsync(int userId, LoanApplication application);
    }
}