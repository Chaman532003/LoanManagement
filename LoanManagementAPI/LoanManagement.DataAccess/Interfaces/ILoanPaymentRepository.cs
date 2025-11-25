using LoanManagement.DataAccess.Models;
using System.Linq.Expressions;

namespace LoanManagement.DataAccess.Interfaces
{
    public interface ILoanPaymentRepository
    {
        Task<LoanPayment?> GetByIdAsync(int id);
        Task<IEnumerable<LoanPayment>> GetAllAsync();
        Task<IEnumerable<LoanPayment>> FindAsync(Expression<Func<LoanPayment, bool>> predicate);
        Task<LoanPayment> AddAsync(LoanPayment entity);
        Task UpdateAsync(LoanPayment entity);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<IEnumerable<LoanPayment>> GetByLoanIdAsync(int loanId);
        Task<IEnumerable<LoanPayment>> GetByEMIIdAsync(int emiId);
        Task<IEnumerable<LoanPayment>> GetPaymentsByDateRangeAsync(DateTime startDate, DateTime endDate);
    }
}