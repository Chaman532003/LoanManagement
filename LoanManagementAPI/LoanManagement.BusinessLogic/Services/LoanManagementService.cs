using AutoMapper;
using LoanManagement.BusinessLogic.Interfaces;
using LoanManagement.DataAccess.Interfaces;
using LoanManagement.DataAccess.Models;
using LoanManagement.DataAccess.Models.Enums;

namespace LoanManagement.BusinessLogic.Services
{
    public class LoanManagementService : ILoanManagementService
    {
        private readonly ILoanDetailsRepository _loanDetailsRepository;
        private readonly IEMIScheduleRepository _emiRepository;
        private readonly ILoanPaymentRepository _paymentRepository;
        private readonly IMapper _mapper;

        public LoanManagementService(
            ILoanDetailsRepository loanDetailsRepository,
            IEMIScheduleRepository emiRepository,
            ILoanPaymentRepository paymentRepository,
            IMapper mapper)
        {
            _loanDetailsRepository = loanDetailsRepository;
            _emiRepository = emiRepository;
            _paymentRepository = paymentRepository;
            _mapper = mapper;
        }

        public async Task<LoanDetails?> GetLoanDetailsAsync(int loanId)
        {
            return await _loanDetailsRepository.GetByIdAsync(loanId);
        }

        public async Task<IEnumerable<LoanDetails>> GetUserLoansAsync(int userId)
        {
            return await _loanDetailsRepository.GetActiveLoansByUserAsync(userId);
        }

        public async Task<bool> CloseLoanAsync(int loanId)
        {
            var loan = await _loanDetailsRepository.GetByIdAsync(loanId);
            if (loan == null) return false;

            loan.LoanStatus = LoanStatus.Closed;
            loan.IsFullyPaid = true;
            await _loanDetailsRepository.UpdateAsync(loan);
            return true;
        }

        public async Task<decimal> GetOutstandingAmountAsync(int loanId)
        {
            var allEMIs = await _emiRepository.GetByLoanIdAsync(loanId);
            return allEMIs
                .Where(e => e.Status == EMIStatus.Pending)
                .Sum(e => e.PrincipalComponent + e.InterestComponent);
        }

        public async Task<IEnumerable<EMISchedule>> GetEMIScheduleAsync(int loanId)
        {
            return await _emiRepository.GetByLoanIdAsync(loanId);
        }

        public async Task GenerateEMIScheduleAsync(int loanId)
        {
            var loan = await _loanDetailsRepository.GetByIdAsync(loanId);
            if (loan == null) return;

            var monthlyRate = loan.InterestRate / 100 / 12;
            var emiAmount = CalculateEMI(loan.SanctionedAmount, monthlyRate, loan.TotalEMIs);
            var balance = loan.SanctionedAmount;

            for (int i = 1; i <= loan.TotalEMIs; i++)
            {
                var interestComponent = balance * monthlyRate;
                var principalComponent = emiAmount - interestComponent;
                balance -= principalComponent;

                var emi = new EMISchedule
                {
                    LoanId = loanId,
                    EMI_Number = i,
                    PrincipalComponent = Math.Round(principalComponent, 2),
                    InterestComponent = Math.Round(interestComponent, 2),
                    DueDate = loan.StartDate.AddMonths(i)
                };

                await _emiRepository.AddAsync(emi);
            }
        }

        private decimal CalculateEMI(decimal principal, decimal rate, int tenure)
        {
            if (rate == 0) return principal / tenure;
            
            var factor = Math.Pow((double)(1 + rate), tenure);
            return principal * rate * (decimal)factor / (decimal)(factor - 1);
        }
    }
}