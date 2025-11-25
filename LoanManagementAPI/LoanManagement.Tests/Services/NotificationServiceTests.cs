using AutoMapper;
using LoanManagement.BusinessLogic.Interfaces;
using LoanManagement.BusinessLogic.Services;
using LoanManagement.DataAccess.Interfaces;
using LoanManagement.DataAccess.Models;
using Moq;

namespace LoanManagement.Tests.Services
{
    public class NotificationServiceTests
    {
        private readonly Mock<INotificationRepository> _mockNotificationRepository;
        private readonly Mock<IMapper> _mockMapper;
        private readonly NotificationService _notificationService;

        public NotificationServiceTests()
        {
            _mockNotificationRepository = new Mock<INotificationRepository>();
            _mockMapper = new Mock<IMapper>();
            _notificationService = new NotificationService(_mockNotificationRepository.Object, _mockMapper.Object);
        }

        [Fact]
        public async Task SendNotificationAsync_WithMessage_ShouldCreateNotification()
        {
            var userId = 1;
            var message = "Test notification";
            var notification = new Notification { NotificationId = 1, UserId = userId, Message = message };
            
            _mockNotificationRepository.Setup(r => r.AddAsync(It.IsAny<Notification>())).ReturnsAsync(notification);

            await _notificationService.SendNotificationAsync(userId, message);

            _mockNotificationRepository.Verify(r => r.AddAsync(It.Is<Notification>(n => 
                n.UserId == userId && n.Message == message)), Times.Once);
        }

        [Fact]
        public async Task SendLoanApprovalNotificationAsync_ShouldCreateApprovalNotification()
        {
            var userId = 1;
            var application = new LoanApplication { LoanApplicationId = 1, RequestedAmount = 100000 };
            var notification = new Notification { NotificationId = 1, UserId = userId };
            
            _mockNotificationRepository.Setup(r => r.AddAsync(It.IsAny<Notification>())).ReturnsAsync(notification);

            await _notificationService.SendLoanApprovalNotificationAsync(userId, application);

            _mockNotificationRepository.Verify(r => r.AddAsync(It.Is<Notification>(n => 
                n.UserId == userId && n.Message.Contains("loan application"))), Times.Once);
        }

        [Fact]
        public async Task GetUserNotificationsAsync_ShouldReturnUserNotifications()
        {
            var userId = 1;
            var notifications = new List<Notification>
            {
                new Notification { NotificationId = 1, UserId = userId, Message = "Test 1" },
                new Notification { NotificationId = 2, UserId = userId, Message = "Test 2" }
            };
            
            _mockNotificationRepository.Setup(r => r.GetByUserIdAsync(userId)).ReturnsAsync(notifications);

            var result = await _notificationService.GetUserNotificationsAsync(userId);

            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
            _mockNotificationRepository.Verify(r => r.GetByUserIdAsync(userId), Times.Once);
        }

        [Fact]
        public async Task MarkAsReadAsync_ShouldUpdateNotification()
        {
            var notificationId = 1;
            
            _mockNotificationRepository.Setup(r => r.MarkAsReadAsync(notificationId)).Returns(Task.CompletedTask);

            var result = await _notificationService.MarkAsReadAsync(notificationId);

            Assert.True(result);
            _mockNotificationRepository.Verify(r => r.MarkAsReadAsync(notificationId), Times.Once);
        }
    }
}