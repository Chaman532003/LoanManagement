using AutoMapper;
using LoanManagement.BusinessLogic.DTOs.Request;
using LoanManagement.BusinessLogic.Interfaces;
using LoanManagement.BusinessLogic.Services;
using LoanManagement.DataAccess.Interfaces;
using LoanManagement.DataAccess.Models;
using LoanManagement.DataAccess.Models.Enums;
using Microsoft.Extensions.Logging;
using Moq;

namespace LoanManagement.Tests.Services
{
    public class LoanApplicationServiceTests
    {
        private readonly Mock<ILoanApplicationRepository> _mockLoanApplicationRepository;
        private readonly Mock<ILoanDetailsRepository> _mockLoanDetailsRepository;
        private readonly Mock<IEMIScheduleService> _mockEmiScheduleService;
        private readonly Mock<IUserRepository> _mockUserRepository;
        private readonly Mock<IMapper> _mockMapper;
        private readonly Mock<ILogger<LoanApplicationService>> _mockLogger;
        private readonly Mock<INotificationService> _mockNotificationService;
        private readonly LoanApplicationService _loanApplicationService;

        public LoanApplicationServiceTests()
        {
            _mockLoanApplicationRepository = new Mock<ILoanApplicationRepository>();
            _mockLoanDetailsRepository = new Mock<ILoanDetailsRepository>();
            _mockEmiScheduleService = new Mock<IEMIScheduleService>();
            _mockUserRepository = new Mock<IUserRepository>();
            _mockMapper = new Mock<IMapper>();
            _mockLogger = new Mock<ILogger<LoanApplicationService>>();
            _mockNotificationService = new Mock<INotificationService>();
            
            _loanApplicationService = new LoanApplicationService(
                _mockLoanApplicationRepository.Object,
                _mockLoanDetailsRepository.Object,
                _mockEmiScheduleService.Object,
                _mockUserRepository.Object,
                _mockMapper.Object,
                _mockLogger.Object,
                _mockNotificationService.Object);
        }

        [Fact]
        public async Task SubmitApplicationAsync_WithValidUser_ShouldReturnApplication()
        {
            var userId = 1;
            var applicationDto = new LoanApplicationDto { RequestedAmount = 100000, TenureMonths = 12 };
            var user = new User { UserId = userId, MonthlySalary = 50000 };
            var application = new LoanApplication { LoanApplicationId = 1, UserId = userId };
            
            _mockUserRepository.Setup(r => r.GetByIdAsync(userId)).ReturnsAsync(user);
            _mockLoanApplicationRepository.Setup(r => r.GetByUserIdAsync(userId)).ReturnsAsync(new List<LoanApplication>());
            _mockMapper.Setup(m => m.Map<LoanApplication>(applicationDto)).Returns(application);
            _mockLoanApplicationRepository.Setup(r => r.AddAsync(It.IsAny<LoanApplication>())).ReturnsAsync(application);

            var result = await _loanApplicationService.SubmitApplicationAsync(userId, applicationDto);

            Assert.NotNull(result);
            Assert.Equal(userId, result.UserId);
            _mockLoanApplicationRepository.Verify(r => r.AddAsync(It.IsAny<LoanApplication>()), Times.Once);
        }

        [Fact]
        public async Task ApproveApplicationAsync_WithValidApplication_ShouldReturnTrue()
        {
            var applicationId = 1;
            var sanctionedAmount = 100000m;
            var interestRate = 10.5m;
            var application = new LoanApplication 
            { 
                LoanApplicationId = applicationId, 
                UserId = 1, 
                TenureMonths = 12,
                Status = ApplicationStatus.Pending 
            };
            
            _mockLoanApplicationRepository.Setup(r => r.GetByIdAsync(applicationId)).ReturnsAsync(application);
            _mockLoanApplicationRepository.Setup(r => r.UpdateAsync(It.IsAny<LoanApplication>())).Returns(Task.CompletedTask);
            _mockLoanDetailsRepository.Setup(r => r.AddAsync(It.IsAny<LoanDetails>())).ReturnsAsync(new LoanDetails());
            _mockNotificationService.Setup(n => n.SendLoanApprovalNotificationAsync(It.IsAny<int>(), It.IsAny<LoanApplication>())).Returns(Task.CompletedTask);

            var result = await _loanApplicationService.ApproveApplicationAsync(applicationId, sanctionedAmount, interestRate);

            Assert.True(result);
            Assert.Equal(ApplicationStatus.Approved, application.Status);
            _mockLoanApplicationRepository.Verify(r => r.UpdateAsync(application), Times.Once);
            _mockLoanDetailsRepository.Verify(r => r.AddAsync(It.IsAny<LoanDetails>()), Times.Once);
        }

        [Fact]
        public async Task RejectApplicationAsync_WithValidApplication_ShouldReturnTrue()
        {
            var applicationId = 1;
            var remarks = "Insufficient income";
            var application = new LoanApplication 
            { 
                LoanApplicationId = applicationId, 
                UserId = 1,
                Status = ApplicationStatus.Pending 
            };
            
            _mockLoanApplicationRepository.Setup(r => r.GetByIdAsync(applicationId)).ReturnsAsync(application);
            _mockLoanApplicationRepository.Setup(r => r.UpdateAsync(It.IsAny<LoanApplication>())).Returns(Task.CompletedTask);
            _mockNotificationService.Setup(n => n.SendLoanApprovalNotificationAsync(It.IsAny<int>(), It.IsAny<LoanApplication>())).Returns(Task.CompletedTask);

            var result = await _loanApplicationService.RejectApplicationAsync(applicationId, remarks);

            Assert.True(result);
            Assert.Equal(ApplicationStatus.Rejected, application.Status);
            Assert.Equal(remarks, application.Remarks);
            _mockLoanApplicationRepository.Verify(r => r.UpdateAsync(application), Times.Once);
        }

        [Fact]
        public async Task GetApplicationByIdAsync_WithValidId_ShouldReturnApplication()
        {
            var applicationId = 1;
            var application = new LoanApplication { LoanApplicationId = applicationId };
            
            _mockLoanApplicationRepository.Setup(r => r.GetByIdAsync(applicationId)).ReturnsAsync(application);

            var result = await _loanApplicationService.GetApplicationByIdAsync(applicationId);

            Assert.NotNull(result);
            Assert.Equal(applicationId, result.LoanApplicationId);
            _mockLoanApplicationRepository.Verify(r => r.GetByIdAsync(applicationId), Times.Once);
        }

        [Fact]
        public async Task GetPendingApplicationsAsync_ShouldReturnPendingApplications()
        {
            var pendingApplications = new List<LoanApplication>
            {
                new LoanApplication { LoanApplicationId = 1, Status = ApplicationStatus.Pending },
                new LoanApplication { LoanApplicationId = 2, Status = ApplicationStatus.Pending }
            };
            
            _mockLoanApplicationRepository.Setup(r => r.GetByStatusAsync(ApplicationStatus.Pending)).ReturnsAsync(pendingApplications);

            var result = await _loanApplicationService.GetPendingApplicationsAsync();

            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
            _mockLoanApplicationRepository.Verify(r => r.GetByStatusAsync(ApplicationStatus.Pending), Times.Once);
        }
    }
}