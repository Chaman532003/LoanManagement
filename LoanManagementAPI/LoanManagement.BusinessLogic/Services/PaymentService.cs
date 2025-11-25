using AutoMapper;
using LoanManagement.BusinessLogic.Interfaces;
using LoanManagement.DataAccess.Interfaces;
using LoanManagement.DataAccess.Models;
using LoanManagement.DataAccess.Models.Enums;
using LoanManagement.BusinessLogic.DTOs.Request;
using LoanManagement.BusinessLogic.DTOs.Response;

namespace LoanManagement.BusinessLogic.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly ILoanPaymentRepository _paymentRepository;
        private readonly IEMIScheduleRepository _emiRepository;
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;
        private readonly INotificationService _notificationService;

        public PaymentService(
            ILoanPaymentRepository paymentRepository,
            IEMIScheduleRepository emiRepository,
            IUserRepository userRepository,
            IMapper mapper,
            INotificationService notificationService)
        {
            _paymentRepository = paymentRepository;
            _emiRepository = emiRepository;
            _userRepository = userRepository;
            _mapper = mapper;
            _notificationService = notificationService;
        }

        public async Task<LoanPayment> ProcessPaymentAsync(PaymentDto paymentDto)
        {
            var payment = _mapper.Map<LoanPayment>(paymentDto);
            
            var emi = await _emiRepository.GetByIdAsync(paymentDto.EMIId);
            if (emi != null)
            {
                payment.LoanId = emi.LoanId;
            }

            return await _paymentRepository.AddAsync(payment);
        }

        public async Task<LoanPayment> ProcessPaymentAsync(int emiId, decimal amount, string paymentMode, string transactionReference)
        {
            var payment = new LoanPayment
            {
                EMIId = emiId,
                AmountPaid = amount,
                PaymentMode = Enum.Parse<PaymentMode>(paymentMode),
                TransactionReference = transactionReference
            };

            var emi = await _emiRepository.GetByIdAsync(emiId);
            if (emi != null)
            {
                payment.LoanId = emi.LoanId;
            }

            return await _paymentRepository.AddAsync(payment);
        }

        public async Task<LoanPayment?> GetPaymentByIdAsync(int paymentId)
        {
            return await _paymentRepository.GetByIdAsync(paymentId);
        }

        public async Task<IEnumerable<LoanPayment>> GetPaymentHistoryAsync(int loanId)
        {
            return await _paymentRepository.GetByLoanIdAsync(loanId);
        }

        public async Task<IEnumerable<EMISchedule>> GetOverdueEMIsAsync(int userId)
        {
            return await _emiRepository.GetOverdueEMIsAsync();
        }

        public async Task<IEnumerable<EMISchedule>> GetUpcomingEMIsAsync(int userId, int days)
        {
            var targetDate = DateTime.UtcNow.AddDays(days);
            return await _emiRepository.GetUpcomingEMIsAsync(targetDate);
        }

        public async Task<bool> MarkEMIAsPaidAsync(int emiId)
        {
            var emi = await _emiRepository.GetByIdAsync(emiId);
            if (emi == null) return false;

            emi.Status = EMIStatus.Paid;
            await _emiRepository.UpdateAsync(emi);
            return true;
        }

        public async Task<IEnumerable<object>> GetActiveLoansWithEMIAsync(int userId)
        {
            var emis = await _emiRepository.GetByUserIdAsync(userId);
            var pendingEmis = emis.Where(e => e.Status == EMIStatus.Pending).ToList();
            
            var result = pendingEmis
                .GroupBy(e => e.LoanId)
                .Select(g =>
                {
                    var nextEmi = g.OrderBy(e => e.DueDate).First();
                    return new LoanWithEMIDto
                    {
                        LoanId = g.Key,
                        NextEMI = new NextEMIDto
                        {
                            EMIId = nextEmi.EMIId,
                            EMIAmount = nextEmi.PrincipalComponent + nextEmi.InterestComponent,
                            DueDate = nextEmi.DueDate
                        },
                        TotalPending = g.Count(),
                        TotalAmount = g.Sum(e => e.PrincipalComponent + e.InterestComponent)
                    };
                })
                .ToList();
            
            return result;
        }

        public async Task<IEnumerable<object>> GetAllLoansWithEMIAsync(int userId)
        {
            var emis = await _emiRepository.GetByUserIdAsync(userId);
            
            var result = emis
                .GroupBy(e => e.LoanId)
                .Select(g => new
                {
                    LoanId = g.Key,
                    EMIs = g.OrderBy(e => e.DueDate).Select(e => new
                    {
                        EMIId = e.EMIId,
                        EMINumber = e.EMI_Number,
                        Amount = e.PrincipalComponent + e.InterestComponent,
                        DueDate = e.DueDate,
                        Status = e.Status.ToString(),
                        IsPaid = e.Status == EMIStatus.Paid
                    }).ToList(),
                    TotalEMIs = g.Count(),
                    PaidEMIs = g.Count(e => e.Status == EMIStatus.Paid),
                    PendingEMIs = g.Count(e => e.Status == EMIStatus.Pending)
                })
                .ToList();
            
            return result;
        }

        public async Task ProcessEMIPaymentAsync(int loanId, int emiScheduleId, decimal amount, string paymentMode, int userId)
        {
            var emi = await _emiRepository.GetByIdAsync(emiScheduleId);
            if (emi == null) throw new Exception("EMI not found");
            if (emi.LoanId != loanId) throw new Exception("EMI does not belong to this loan");

            var bankAccount = await _userRepository.GetBankAccountByUserIdAsync(userId);

            var payment = new LoanPayment
            {
                LoanId = loanId,
                EMIId = emiScheduleId,
                AmountPaid = amount,
                PaymentMode = Enum.Parse<PaymentMode>(paymentMode),
                TransactionReference = $"TXN{DateTime.UtcNow.Ticks}",
                PaymentDate = DateTime.UtcNow,
                PaymentStatus = PaymentStatus.Paid,
                BankAccountId = bankAccount?.Id
            };

            await _paymentRepository.AddAsync(payment);

            emi.Status = EMIStatus.Paid;
            await _emiRepository.UpdateAsync(emi);
            
            // Send notification
            var message = $"Payment of ₹{amount} received for EMI #{emi.EMI_Number}. Transaction ID: {payment.TransactionReference}";
            await _notificationService.SendNotificationAsync(userId, message);
        }
    }
}