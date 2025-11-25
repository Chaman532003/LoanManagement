using LoanManagement.DataAccess.Models;
using LoanManagement.DataAccess.Models.Enums;

namespace LoanManagement.DataAccess.Interfaces
{
    public interface ILoanDetailsRepository
    {
        Task<LoanDetails?> GetByIdAsync(int id);
        Task<IEnumerable<LoanDetails>> GetAllAsync();

        Task<LoanDetails> AddAsync(LoanDetails entity);
        Task UpdateAsync(LoanDetails entity);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<LoanDetails?> GetByLoanApplicationIdAsync(int loanApplicationId);
        Task<IEnumerable<LoanDetails>> GetByStatusAsync(LoanStatus status);
        Task<IEnumerable<LoanDetails>> GetActiveLoansByUserAsync(int userId);
    }
}