using AutoMapper;
using LoanManagement.BusinessLogic.DTOs.Request;
using LoanManagement.BusinessLogic.Interfaces;
using LoanManagement.BusinessLogic.Services;
using LoanManagement.DataAccess.Interfaces;
using LoanManagement.DataAccess.Models;
using LoanManagement.DataAccess.Models.Enums;
using Moq;

namespace LoanManagement.Tests.Services
{
    public class PaymentServiceTests
    {
        private readonly Mock<ILoanPaymentRepository> _mockPaymentRepository;
        private readonly Mock<IEMIScheduleRepository> _mockEmiRepository;
        private readonly Mock<IUserRepository> _mockUserRepository;
        private readonly Mock<IMapper> _mockMapper;
        private readonly Mock<INotificationService> _mockNotificationService;
        private readonly PaymentService _paymentService;

        public PaymentServiceTests()
        {
            _mockPaymentRepository = new Mock<ILoanPaymentRepository>();
            _mockEmiRepository = new Mock<IEMIScheduleRepository>();
            _mockUserRepository = new Mock<IUserRepository>();
            _mockMapper = new Mock<IMapper>();
            _mockNotificationService = new Mock<INotificationService>();
            
            _paymentService = new PaymentService(
                _mockPaymentRepository.Object,
                _mockEmiRepository.Object,
                _mockUserRepository.Object,
                _mockMapper.Object,
                _mockNotificationService.Object);
        }

        [Fact]
        public async Task ProcessPaymentAsync_WithValidPaymentDto_ShouldReturnPayment()
        {
            var paymentDto = new PaymentDto { EMIId = 1, Amount = 5000 };
            var payment = new LoanPayment { LoanPaymentId = 1, EMIId = 1, AmountPaid = 5000 };
            var emi = new EMISchedule { EMIId = 1, LoanId = 1 };
            
            _mockMapper.Setup(m => m.Map<LoanPayment>(paymentDto)).Returns(payment);
            _mockEmiRepository.Setup(r => r.GetByIdAsync(paymentDto.EMIId)).ReturnsAsync(emi);
            _mockPaymentRepository.Setup(r => r.AddAsync(It.IsAny<LoanPayment>())).ReturnsAsync(payment);

            var result = await _paymentService.ProcessPaymentAsync(paymentDto);

            Assert.NotNull(result);
            Assert.Equal(payment.AmountPaid, result.AmountPaid);
            _mockPaymentRepository.Verify(r => r.AddAsync(It.IsAny<LoanPayment>()), Times.Once);
        }

        [Fact]
        public async Task ProcessPaymentAsync_WithParameters_ShouldReturnPayment()
        {
            var emiId = 1;
            var amount = 5000m;
            var paymentMode = "UPI";
            var transactionRef = "TXN123";
            var emi = new EMISchedule { EMIId = emiId, LoanId = 1 };
            var payment = new LoanPayment { LoanPaymentId = 1, EMIId = emiId, AmountPaid = amount };
            
            _mockEmiRepository.Setup(r => r.GetByIdAsync(emiId)).ReturnsAsync(emi);
            _mockPaymentRepository.Setup(r => r.AddAsync(It.IsAny<LoanPayment>())).ReturnsAsync(payment);

            var result = await _paymentService.ProcessPaymentAsync(emiId, amount, paymentMode, transactionRef);

            Assert.NotNull(result);
            Assert.Equal(amount, result.AmountPaid);
            Assert.Equal(emiId, result.EMIId);
            _mockPaymentRepository.Verify(r => r.AddAsync(It.IsAny<LoanPayment>()), Times.Once);
        }

        [Fact]
        public async Task GetPaymentByIdAsync_WithValidId_ShouldReturnPayment()
        {
            var paymentId = 1;
            var payment = new LoanPayment { LoanPaymentId = paymentId, AmountPaid = 5000 };
            
            _mockPaymentRepository.Setup(r => r.GetByIdAsync(paymentId)).ReturnsAsync(payment);

            var result = await _paymentService.GetPaymentByIdAsync(paymentId);

            Assert.NotNull(result);
            Assert.Equal(paymentId, result.LoanPaymentId);
            _mockPaymentRepository.Verify(r => r.GetByIdAsync(paymentId), Times.Once);
        }

        [Fact]
        public async Task MarkEMIAsPaidAsync_WithValidEMI_ShouldReturnTrue()
        {
            var emiId = 1;
            var emi = new EMISchedule { EMIId = emiId, Status = EMIStatus.Pending };
            
            _mockEmiRepository.Setup(r => r.GetByIdAsync(emiId)).ReturnsAsync(emi);
            _mockEmiRepository.Setup(r => r.UpdateAsync(It.IsAny<EMISchedule>())).Returns(Task.CompletedTask);

            var result = await _paymentService.MarkEMIAsPaidAsync(emiId);

            Assert.True(result);
            Assert.Equal(EMIStatus.Paid, emi.Status);
            _mockEmiRepository.Verify(r => r.UpdateAsync(emi), Times.Once);
        }

        [Fact]
        public async Task MarkEMIAsPaidAsync_WithInvalidEMI_ShouldReturnFalse()
        {
            var emiId = 999;
            
            _mockEmiRepository.Setup(r => r.GetByIdAsync(emiId)).ReturnsAsync((EMISchedule?)null);

            var result = await _paymentService.MarkEMIAsPaidAsync(emiId);

            Assert.False(result);
            _mockEmiRepository.Verify(r => r.UpdateAsync(It.IsAny<EMISchedule>()), Times.Never);
        }

        [Fact]
        public async Task ProcessEMIPaymentAsync_WithValidData_ShouldProcessSuccessfully()
        {
            var loanId = 1;
            var emiScheduleId = 1;
            var amount = 5000m;
            var paymentMode = "UPI";
            var userId = 1;
            var emi = new EMISchedule { EMIId = emiScheduleId, LoanId = loanId, EMI_Number = 1 };
            var bankAccount = new BankAccount { Id = 1 };
            
            _mockEmiRepository.Setup(r => r.GetByIdAsync(emiScheduleId)).ReturnsAsync(emi);
            _mockUserRepository.Setup(r => r.GetBankAccountByUserIdAsync(userId)).ReturnsAsync(bankAccount);
            _mockPaymentRepository.Setup(r => r.AddAsync(It.IsAny<LoanPayment>())).ReturnsAsync(new LoanPayment());
            _mockEmiRepository.Setup(r => r.UpdateAsync(It.IsAny<EMISchedule>())).Returns(Task.CompletedTask);
            _mockNotificationService.Setup(n => n.SendNotificationAsync(It.IsAny<int>(), It.IsAny<string>())).Returns(Task.CompletedTask);

            await _paymentService.ProcessEMIPaymentAsync(loanId, emiScheduleId, amount, paymentMode, userId);

            Assert.Equal(EMIStatus.Paid, emi.Status);
            _mockPaymentRepository.Verify(r => r.AddAsync(It.IsAny<LoanPayment>()), Times.Once);
            _mockEmiRepository.Verify(r => r.UpdateAsync(emi), Times.Once);
            _mockNotificationService.Verify(n => n.SendNotificationAsync(userId, It.IsAny<string>()), Times.Once);
        }
    }
}