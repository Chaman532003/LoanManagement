using AutoMapper;
using LoanManagement.BusinessLogic.Interfaces;
using LoanManagement.DataAccess.Interfaces;
using LoanManagement.DataAccess.Models;
using LoanManagement.BusinessLogic.DTOs.Request;
using Microsoft.Extensions.Logging;

namespace LoanManagement.BusinessLogic.Services
{
    public class BankAccountService : IBankAccountService
    {
        private readonly IBankAccountRepository _bankAccountRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<BankAccountService> _logger;

        public BankAccountService(IBankAccountRepository bankAccountRepository, IMapper mapper, ILogger<BankAccountService> logger)
        {
            _bankAccountRepository = bankAccountRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<BankAccount> AddBankAccountAsync(int userId, BankAccountRequestDto request)
        {
            _logger.LogInformation("Adding bank account for user: {UserId}", userId);
            
            var bankAccount = _mapper.Map<BankAccount>(request);
            bankAccount.UserId = userId;
            bankAccount.CreatedAt = DateTime.UtcNow;
            bankAccount.UpdatedAt = DateTime.UtcNow;
            
            return await _bankAccountRepository.AddAsync(bankAccount);
        }

        public async Task<IEnumerable<BankAccount>> GetUserBankAccountsAsync(int userId)
        {
            return await _bankAccountRepository.GetByUserIdAsync(userId);
        }

        public async Task<bool> VerifyBankAccountAsync(int accountId)
        {
            _logger.LogInformation("Verifying bank account: {AccountId}", accountId);
            
            var account = await _bankAccountRepository.GetByIdAsync(accountId);
            if (account == null) return false;
            
            account.VerificationStatus = DataAccess.Models.Enums.VerificationStatus.Verified;
            account.UpdatedAt = DateTime.UtcNow;
            
            await _bankAccountRepository.UpdateAsync(account);
            return true;
        }

        public async Task<bool> SetPrimaryAccountAsync(int userId, int accountId)
        {
            _logger.LogInformation("Setting primary account: {AccountId} for user: {UserId}", accountId, userId);
            
            // Check if account exists and belongs to user
            var account = await _bankAccountRepository.GetByIdAsync(accountId);
            if (account == null || account.UserId != userId) return false;
            
            // Get all user accounts
            var userAccounts = await _bankAccountRepository.GetByUserIdAsync(userId);
            
            // Update all accounts in memory first
            foreach (var acc in userAccounts)
            {
                acc.IsPrimary = acc.Id == accountId;
                acc.UpdatedAt = DateTime.UtcNow;
            }
            
            // Update all accounts at once
            foreach (var acc in userAccounts)
            {
                await _bankAccountRepository.UpdateAsync(acc);
            }
            
            return true;
        }

        public async Task<bool> DeleteBankAccountAsync(int accountId)
        {
            _logger.LogInformation("Deleting bank account: {AccountId}", accountId);
            await _bankAccountRepository.DeleteAsync(accountId);
            return true;
        }

        public async Task<BankAccount?> GetBankAccountByIdAsync(int accountId)
        {
            return await _bankAccountRepository.GetByIdAsync(accountId);
        }
    }
}