using LoanManagement.DataAccess.Models;

namespace LoanManagement.BusinessLogic.Interfaces
{
    public interface ILoanTypeService
    {
        Task<LoanType?> GetLoanTypeByIdAsync(int loanTypeId);
        Task<IEnumerable<LoanType>> GetAllLoanTypesAsync();
        Task<LoanType> CreateLoanTypeAsync(LoanType loanType);
        Task<bool> UpdateLoanTypeAsync(LoanType loanType);
        Task<bool> LoanTypeExistsAsync(int loanTypeId);
    }
}