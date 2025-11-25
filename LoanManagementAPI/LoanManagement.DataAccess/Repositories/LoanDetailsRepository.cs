using LoanManagement.DataAccess.Data;
using LoanManagement.DataAccess.Interfaces;
using LoanManagement.DataAccess.Models;
using LoanManagement.DataAccess.Models.Enums;
using Microsoft.EntityFrameworkCore;
namespace LoanManagement.DataAccess.Repositories
{
    public class LoanDetailsRepository : ILoanDetailsRepository
    {
        private readonly LoanManagementDbContext _context;

        public LoanDetailsRepository(LoanManagementDbContext context)
        {
            _context = context;
        }

        public async Task<LoanDetails?> GetByIdAsync(int id)
        {
            return await _context.LoanDetails
                .AsNoTracking()
                .Include(ld => ld.LoanApplication)
                    .ThenInclude(la => la!.User)
                .Include(ld => ld.EMISchedules.OrderBy(e => e.EMI_Number))
                .FirstOrDefaultAsync(ld => ld.LoanId == id);
        }

        public async Task<IEnumerable<LoanDetails>> GetAllAsync()
        {
            return await _context.LoanDetails
                .AsNoTracking()
                .Include(ld => ld.LoanApplication)
                    .ThenInclude(la => la!.User)
                .OrderByDescending(ld => ld.StartDate)
                .ToListAsync();
        }



        public async Task<LoanDetails> AddAsync(LoanDetails entity)
        {
            entity.StartDate = DateTime.UtcNow;
            entity.EndDate = entity.StartDate.AddMonths(entity.TotalEMIs);
            entity.LoanStatus = LoanStatus.Active;
            entity.IsFullyPaid = false;

            await _context.LoanDetails.AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task UpdateAsync(LoanDetails entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var loanDetails = await _context.LoanDetails.FindAsync(id);
            if (loanDetails != null)
            {
                _context.LoanDetails.Remove(loanDetails);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.LoanDetails
                .AsNoTracking()
                .AnyAsync(ld => ld.LoanId == id);
        }

        public async Task<LoanDetails?> GetByLoanApplicationIdAsync(int loanApplicationId)
        {
            return await _context.LoanDetails
                .AsNoTracking()
                .Include(ld => ld.LoanApplication)
                .Include(ld => ld.EMISchedules.OrderBy(e => e.EMI_Number))
                .FirstOrDefaultAsync(ld => ld.LoanApplicationId == loanApplicationId);
        }

        public async Task<IEnumerable<LoanDetails>> GetByStatusAsync(LoanStatus status)
        {
            return await _context.LoanDetails
                .AsNoTracking()
                .Include(ld => ld.LoanApplication)
                    .ThenInclude(la => la!.User)
                .Where(ld => ld.LoanStatus == status)
                .OrderByDescending(ld => ld.StartDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<LoanDetails>> GetActiveLoansByUserAsync(int userId)
        {
            return await _context.LoanDetails
                .AsNoTracking()
                .Include(ld => ld.LoanApplication)
                .Include(ld => ld.EMISchedules.Where(e => e.Status == EMIStatus.Pending).OrderBy(e => e.DueDate))
                .Where(ld => ld.LoanApplication!.UserId == userId && ld.LoanStatus == LoanStatus.Active)
                .OrderByDescending(ld => ld.StartDate)
                .ToListAsync();
        }
    }
}