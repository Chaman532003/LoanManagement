using LoanManagement.DataAccess.Data;
using LoanManagement.DataAccess.Interfaces;
using LoanManagement.DataAccess.Models;
using Microsoft.EntityFrameworkCore;

namespace LoanManagement.DataAccess.Repositories
{
    public class BankAccountRepository : IBankAccountRepository
    {
        private readonly LoanManagementDbContext _context;

        public BankAccountRepository(LoanManagementDbContext context)
        {
            _context = context;
        }

        public async Task<BankAccount> AddAsync(BankAccount bankAccount)
        {
            _context.BankAccounts.Add(bankAccount);
            await _context.SaveChangesAsync();
            return bankAccount;
        }

        public async Task<BankAccount?> GetByIdAsync(int id)
        {
            return await _context.BankAccounts
                .Include(ba => ba.User)
                .AsNoTracking()
                .FirstOrDefaultAsync(ba => ba.Id == id);
        }

        public async Task<IEnumerable<BankAccount>> GetByUserIdAsync(int userId)
        {
            return await _context.BankAccounts
                .Where(ba => ba.UserId == userId)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<BankAccount> UpdateAsync(BankAccount bankAccount)
        {
            _context.BankAccounts.Update(bankAccount);
            await _context.SaveChangesAsync();
            return bankAccount;
        }

        public async Task DeleteAsync(int id)
        {
            var bankAccount = await _context.BankAccounts.FindAsync(id);
            if (bankAccount != null)
            {
                _context.BankAccounts.Remove(bankAccount);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<BankAccount>> GetAllAsync()
        {
            return await _context.BankAccounts
                .Include(ba => ba.User)
                .AsNoTracking()
                .ToListAsync();
        }
    }
}