using LoanManagement.DataAccess.Models;

namespace LoanManagement.DataAccess.Interfaces
{
    public interface IBankAccountRepository
    {
        Task<BankAccount> AddAsync(BankAccount bankAccount);
        Task<BankAccount?> GetByIdAsync(int id);
        Task<IEnumerable<BankAccount>> GetByUserIdAsync(int userId);
        Task<BankAccount> UpdateAsync(BankAccount bankAccount);
        Task DeleteAsync(int id);
        Task<IEnumerable<BankAccount>> GetAllAsync();
    }
}