using AutoMapper;
using LoanManagement.BusinessLogic.Interfaces;
using LoanManagement.DataAccess.Interfaces;
using LoanManagement.DataAccess.Models;

namespace LoanManagement.BusinessLogic.Services
{
    public class NotificationService : INotificationService
    {
        private readonly INotificationRepository _notificationRepository;
        private readonly IMapper _mapper;

        public NotificationService(INotificationRepository notificationRepository, IMapper mapper)
        {
            _notificationRepository = notificationRepository;
            _mapper = mapper;
        }

        public async Task SendNotificationAsync(int userId, string message)
        {
            var notification = new Notification
            {
                UserId = userId,
                Message = message,
                IsRead = false
            };

            await _notificationRepository.AddAsync(notification);
        }

        public async Task<IEnumerable<Notification>> GetUserNotificationsAsync(int userId)
        {
            return await _notificationRepository.GetByUserIdAsync(userId);
        }

        public async Task<IEnumerable<Notification>> GetUnreadNotificationsAsync(int userId)
        {
            return await _notificationRepository.GetUnreadByUserIdAsync(userId);
        }

        public async Task<bool> MarkAsReadAsync(int notificationId)
        {
            await _notificationRepository.MarkAsReadAsync(notificationId);
            return true;
        }

        public async Task SendPaymentReminderAsync(int userId, EMISchedule emi)
        {
            var message = $"Payment reminder: EMI #{emi.EMI_Number} of ₹{emi.PrincipalComponent + emi.InterestComponent} is due on {emi.DueDate:dd/MM/yyyy}";
            await SendNotificationAsync(userId, message);
        }

        public async Task SendLoanApprovalNotificationAsync(int userId, LoanApplication application)
        {
            var message = $"Your loan application for ₹{application.RequestedAmount} has been {application.Status}";
            await SendNotificationAsync(userId, message);
        }
    }
}