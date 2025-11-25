using LoanManagement.DataAccess.Data;
using LoanManagement.DataAccess.Interfaces;
using LoanManagement.DataAccess.Models;
using LoanManagement.DataAccess.Models.Enums;
using Microsoft.EntityFrameworkCore;
namespace LoanManagement.DataAccess.Repositories
{
    public class EMIScheduleRepository : IEMIScheduleRepository
    {
        private readonly LoanManagementDbContext _context;

        public EMIScheduleRepository(LoanManagementDbContext context)
        {
            _context = context;
        }

        public async Task<EMISchedule?> GetByIdAsync(int id)
        {
            return await _context.EMISchedules
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.EMIId == id);
        }

        public async Task<IEnumerable<EMISchedule>> GetAllAsync()
        {
            return await _context.EMISchedules
                .AsNoTracking()
                .Include(e => e.LoanDetails)
                .OrderBy(e => e.DueDate)
                .ToListAsync();
        }



        public async Task<EMISchedule> AddAsync(EMISchedule entity)
        {
            entity.Status = EMIStatus.Pending;
            await _context.EMISchedules.AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task UpdateAsync(EMISchedule entity)
        {
            var existing = await _context.EMISchedules.FindAsync(entity.EMIId);
            if (existing != null)
            {
                existing.Status = entity.Status;
                existing.PrincipalComponent = entity.PrincipalComponent;
                existing.InterestComponent = entity.InterestComponent;
                existing.DueDate = entity.DueDate;
                existing.EMI_Number = entity.EMI_Number;
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteAsync(int id)
        {
            var emiSchedule = await _context.EMISchedules.FindAsync(id);
            if (emiSchedule != null)
            {
                _context.EMISchedules.Remove(emiSchedule);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.EMISchedules
                .AsNoTracking()
                .AnyAsync(e => e.EMIId == id);
        }

        public async Task<IEnumerable<EMISchedule>> GetByLoanIdAsync(int loanId)
        {
            return await _context.EMISchedules
                .AsNoTracking()
                .Include(e => e.LoanPayments)
                .Where(e => e.LoanId == loanId)
                .OrderBy(e => e.EMI_Number)
                .ToListAsync();
        }

        public async Task<IEnumerable<EMISchedule>> GetOverdueEMIsAsync()
        {
            var currentDate = DateTime.UtcNow.Date;
            
            return await _context.EMISchedules
                .AsNoTracking()
                .Include(e => e.LoanDetails)
                    .ThenInclude(ld => ld!.LoanApplication)
                        .ThenInclude(la => la!.User)
                .Where(e => e.DueDate.Date < currentDate && e.Status == EMIStatus.Pending)
                .OrderBy(e => e.DueDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<EMISchedule>> GetUpcomingEMIsAsync(DateTime date)
        {
            var targetDate = date.Date;
            
            return await _context.EMISchedules
                .AsNoTracking()
                .Include(e => e.LoanDetails)
                    .ThenInclude(ld => ld!.LoanApplication)
                        .ThenInclude(la => la!.User)
                .Where(e => e.DueDate.Date <= targetDate && e.Status == EMIStatus.Pending)
                .OrderBy(e => e.DueDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<EMISchedule>> GetUpcomingByUserIdAsync(int userId)
        {
            return await _context.EMISchedules
                .Include(e => e.LoanDetails)
                .ThenInclude(ld => ld.LoanApplication)
                .Where(e => e.LoanDetails.LoanApplication.UserId == userId && 
                           e.Status == EMIStatus.Pending && 
                           e.DueDate >= DateTime.UtcNow)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<IEnumerable<EMISchedule>> GetOverdueByUserIdAsync(int userId)
        {
            return await _context.EMISchedules
                .Include(e => e.LoanDetails)
                .ThenInclude(ld => ld.LoanApplication)
                .Where(e => e.LoanDetails.LoanApplication.UserId == userId && 
                           e.Status == EMIStatus.Pending && 
                           e.DueDate < DateTime.UtcNow)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<IEnumerable<EMISchedule>> GetByUserIdAsync(int userId)
        {
            return await _context.EMISchedules
                .AsNoTracking()
                .Where(e => e.LoanDetails.LoanApplication.UserId == userId)
                .OrderBy(e => e.DueDate)
                .ToListAsync();
        }
    }
}