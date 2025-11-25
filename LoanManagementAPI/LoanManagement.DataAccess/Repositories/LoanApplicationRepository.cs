using LoanManagement.DataAccess.Data;
using LoanManagement.DataAccess.Interfaces;
using LoanManagement.DataAccess.Models;
using LoanManagement.DataAccess.Models.Enums;
using Microsoft.EntityFrameworkCore;
namespace LoanManagement.DataAccess.Repositories
{
    public class LoanApplicationRepository : ILoanApplicationRepository
    {
        private readonly LoanManagementDbContext _context;

        public LoanApplicationRepository(LoanManagementDbContext context)
        {
            _context = context;
        }

        public async Task<LoanApplication?> GetByIdAsync(int id)
        {
            return await _context.LoanApplications
                .AsNoTracking()
                .Include(la => la.User)
                .Include(la => la.LoanType)
                .Include(la => la.Documents)
                .FirstOrDefaultAsync(la => la.LoanApplicationId == id);
        }

        public async Task<IEnumerable<LoanApplication>> GetAllAsync()
        {
            return await _context.LoanApplications
                .AsNoTracking()
                .Include(la => la.User)
                .Include(la => la.LoanType)
                .OrderByDescending(la => la.AppliedDate)
                .ToListAsync();
        }



        public async Task<LoanApplication> AddAsync(LoanApplication entity)
        {
            entity.AppliedDate = DateTime.UtcNow;
            entity.Status = ApplicationStatus.Pending;
            await _context.LoanApplications.AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task UpdateAsync(LoanApplication entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var application = await _context.LoanApplications.FindAsync(id);
            if (application != null)
            {
                _context.LoanApplications.Remove(application);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.LoanApplications
                .AsNoTracking()
                .AnyAsync(la => la.LoanApplicationId == id);
        }

        public async Task<IEnumerable<LoanApplication>> GetByUserIdAsync(int userId)
        {
            return await _context.LoanApplications
                .AsNoTracking()
                .Include(la => la.LoanType)
                .Where(la => la.UserId == userId)
                .OrderByDescending(la => la.AppliedDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<LoanApplication>> GetByStatusAsync(ApplicationStatus status)
        {
            return await _context.LoanApplications
                .AsNoTracking()
                .Include(la => la.User)
                .Include(la => la.LoanType)
                .Where(la => la.Status == status)
                .OrderByDescending(la => la.AppliedDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<LoanApplication>> GetByLoanTypeAsync(int loanTypeId)
        {
            return await _context.LoanApplications
                .AsNoTracking()
                .Include(la => la.User)
                .Include(la => la.LoanType)
                .Where(la => la.LoanTypeId == loanTypeId)
                .OrderByDescending(la => la.AppliedDate)
                .ToListAsync();
        }
    }
}