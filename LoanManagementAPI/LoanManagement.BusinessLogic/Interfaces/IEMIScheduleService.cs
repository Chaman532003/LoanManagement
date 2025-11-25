using LoanManagement.DataAccess.Models;
using LoanManagement.DataAccess.Models.Enums;

namespace LoanManagement.BusinessLogic.Interfaces
{
    public interface IEMIScheduleService
    {
        Task<EMISchedule?> GetEMIByIdAsync(int emiId);
        Task<IEnumerable<EMISchedule>> GetEMIsByLoanIdAsync(int loanId);
        Task<IEnumerable<EMISchedule>> GetOverdueEMIsAsync();
        Task<IEnumerable<EMISchedule>> GetUpcomingEMIsAsync(DateTime date);
        Task<bool> UpdateEMIStatusAsync(int emiId, EMIStatus status);
        Task<bool> MarkEMIAsOverdueAsync(int emiId);
        Task<IEnumerable<EMISchedule>> GetEMIScheduleAsync(int loanId);
        Task<IEnumerable<EMISchedule>> GetUpcomingEMIsAsync(int userId);
        Task<IEnumerable<EMISchedule>> GetOverdueEMIsAsync(int userId);
        Task GenerateEMIScheduleAsync(int loanId, decimal loanAmount, decimal interestRate, int tenureMonths, DateTime startDate);
    }
}