using LoanManagement.DataAccess.Models;
using LoanManagement.DataAccess.Models.Enums;

namespace LoanManagement.DataAccess.Interfaces
{
    public interface ILoanApplicationRepository
    {
        Task<LoanApplication?> GetByIdAsync(int id);
        Task<IEnumerable<LoanApplication>> GetAllAsync();
        Task<LoanApplication> AddAsync(LoanApplication entity);
        Task UpdateAsync(LoanApplication entity);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<IEnumerable<LoanApplication>> GetByUserIdAsync(int userId);
        Task<IEnumerable<LoanApplication>> GetByStatusAsync(ApplicationStatus status);
        Task<IEnumerable<LoanApplication>> GetByLoanTypeAsync(int loanTypeId);
    }
}