using AutoMapper;
using LoanManagement.BusinessLogic.Interfaces;
using LoanManagement.DataAccess.Interfaces;
using LoanManagement.DataAccess.Models;
using LoanManagement.DataAccess.Models.Enums;

namespace LoanManagement.BusinessLogic.Services
{
    public class EMIScheduleService : IEMIScheduleService
    {
        private readonly IEMIScheduleRepository _emiRepository;
        private readonly IMapper _mapper;

        public EMIScheduleService(IEMIScheduleRepository emiRepository, IMapper mapper)
        {
            _emiRepository = emiRepository;
            _mapper = mapper;
        }

        public async Task<EMISchedule?> GetEMIByIdAsync(int emiId)
        {
            return await _emiRepository.GetByIdAsync(emiId);
        }

        public async Task<IEnumerable<EMISchedule>> GetEMIsByLoanIdAsync(int loanId)
        {
            return await _emiRepository.GetByLoanIdAsync(loanId);
        }

        public async Task<IEnumerable<EMISchedule>> GetOverdueEMIsAsync()
        {
            return await _emiRepository.GetOverdueEMIsAsync();
        }

        public async Task<IEnumerable<EMISchedule>> GetUpcomingEMIsAsync(DateTime date)
        {
            return await _emiRepository.GetUpcomingEMIsAsync(date);
        }

        public async Task<bool> UpdateEMIStatusAsync(int emiId, EMIStatus status)
        {
            var emi = await _emiRepository.GetByIdAsync(emiId);
            if (emi == null) return false;

            emi.Status = status;
            await _emiRepository.UpdateAsync(emi);
            return true;
        }

        public async Task<bool> MarkEMIAsOverdueAsync(int emiId)
        {
            return await UpdateEMIStatusAsync(emiId, EMIStatus.Overdue);
        }

        public async Task<IEnumerable<EMISchedule>> GetEMIScheduleAsync(int loanId)
        {
            return await _emiRepository.GetByLoanIdAsync(loanId);
        }

        public async Task<IEnumerable<EMISchedule>> GetUpcomingEMIsAsync(int userId)
        {
            return await _emiRepository.GetUpcomingByUserIdAsync(userId);
        }

        public async Task<IEnumerable<EMISchedule>> GetOverdueEMIsAsync(int userId)
        {
            return await _emiRepository.GetOverdueByUserIdAsync(userId);
        }

        public async Task GenerateEMIScheduleAsync(int loanId, decimal loanAmount, decimal interestRate, int tenureMonths, DateTime startDate)
        {
            var monthlyRate = interestRate / 100 / 12;
            var emiAmount = (loanAmount * monthlyRate * (decimal)Math.Pow((double)(1 + monthlyRate), tenureMonths)) / 
                           ((decimal)Math.Pow((double)(1 + monthlyRate), tenureMonths) - 1);
            
            var remainingPrincipal = loanAmount;
            
            for (int i = 1; i <= tenureMonths; i++)
            {
                var interestComponent = remainingPrincipal * monthlyRate;
                var principalComponent = emiAmount - interestComponent;
                remainingPrincipal -= principalComponent;
                
                var emi = new EMISchedule
                {
                    LoanId = loanId,
                    EMI_Number = i,
                    PrincipalComponent = Math.Round(principalComponent, 2),
                    InterestComponent = Math.Round(interestComponent, 2),
                    DueDate = startDate.AddMonths(i),
                    Status = EMIStatus.Pending
                };
                
                await _emiRepository.AddAsync(emi);
            }
        }
    }
}