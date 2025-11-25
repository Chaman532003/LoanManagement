using LoanManagement.DataAccess.Models;

namespace LoanManagement.BusinessLogic.Interfaces
{
    public interface ILoanManagementService
    {
        Task<LoanDetails?> GetLoanDetailsAsync(int loanId);
        Task<IEnumerable<LoanDetails>> GetUserLoansAsync(int userId);
        Task<bool> CloseLoanAsync(int loanId);
        Task<decimal> GetOutstandingAmountAsync(int loanId);
        Task<IEnumerable<EMISchedule>> GetEMIScheduleAsync(int loanId);
        Task GenerateEMIScheduleAsync(int loanId);
    }
}