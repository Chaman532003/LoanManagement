using LoanManagement.DataAccess.Models;
using LoanManagement.BusinessLogic.DTOs.Request;

namespace LoanManagement.BusinessLogic.Interfaces
{
    public interface ILoanApplicationService
    {
        Task<LoanApplication> SubmitApplicationAsync(int userId, LoanApplicationDto applicationDto);
        Task<LoanApplication> SubmitApplicationAsync(LoanApplication application);
        Task<bool> ApproveApplicationAsync(LoanApprovalDto approvalDto);
        Task<bool> ApproveApplicationAsync(int applicationId, decimal sanctionedAmount, decimal interestRate);
        Task<bool> RejectApplicationAsync(int applicationId, string remarks);
        Task<LoanApplication?> GetApplicationByIdAsync(int applicationId);
        Task<IEnumerable<LoanApplication>> GetApplicationsByUserAsync(int userId);
        Task<IEnumerable<LoanApplication>> GetPendingApplicationsAsync();
        Task<IEnumerable<LoanApplication>> GetAllApplicationsAsync();
    }
}