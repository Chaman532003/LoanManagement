using LoanManagement.DataAccess.Models;
using LoanManagement.BusinessLogic.DTOs.Request;

namespace LoanManagement.BusinessLogic.Interfaces
{
    public interface IBankAccountService
    {
        Task<BankAccount> AddBankAccountAsync(int userId, BankAccountRequestDto request);
        Task<IEnumerable<BankAccount>> GetUserBankAccountsAsync(int userId);
        Task<bool> VerifyBankAccountAsync(int accountId);
        Task<bool> SetPrimaryAccountAsync(int userId, int accountId);
        Task<bool> DeleteBankAccountAsync(int accountId);
        Task<BankAccount?> GetBankAccountByIdAsync(int accountId);
    }
}