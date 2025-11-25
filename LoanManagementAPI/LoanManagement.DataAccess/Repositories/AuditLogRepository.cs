using LoanManagement.DataAccess.Data;
using LoanManagement.DataAccess.Interfaces;
using LoanManagement.DataAccess.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace LoanManagement.DataAccess.Repositories
{
    public class AuditLogRepository : IAuditLogRepository
    {
        private readonly LoanManagementDbContext _context;

        public AuditLogRepository(LoanManagementDbContext context)
        {
            _context = context;
        }

        public async Task<AuditLog?> GetByIdAsync(int id)
        {
            return await _context.AuditLogs
                .AsNoTracking()
                .Include(al => al.User)
                .FirstOrDefaultAsync(al => al.LogId == id);
        }

        public async Task<IEnumerable<AuditLog>> GetAllAsync()
        {
            return await _context.AuditLogs
                .AsNoTracking()
                .Include(al => al.User)
                .OrderByDescending(al => al.ActionDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<AuditLog>> FindAsync(Expression<Func<AuditLog, bool>> predicate)
        {
            return await _context.AuditLogs
                .AsNoTracking()
                .Include(al => al.User)
                .Where(predicate)
                .OrderByDescending(al => al.ActionDate)
                .ToListAsync();
        }

        public async Task<AuditLog> AddAsync(AuditLog entity)
        {
            entity.ActionDate = DateTime.UtcNow;
            await _context.AuditLogs.AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task UpdateAsync(AuditLog entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var auditLog = await _context.AuditLogs.FindAsync(id);
            if (auditLog != null)
            {
                _context.AuditLogs.Remove(auditLog);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.AuditLogs
                .AsNoTracking()
                .AnyAsync(al => al.LogId == id);
        }

        public async Task<IEnumerable<AuditLog>> GetByUserIdAsync(int userId)
        {
            return await _context.AuditLogs
                .AsNoTracking()
                .Include(al => al.User)
                .Where(al => al.PerformedBy == userId)
                .OrderByDescending(al => al.ActionDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<AuditLog>> GetByActionTypeAsync(string actionType)
        {
            return await _context.AuditLogs
                .AsNoTracking()
                .Include(al => al.User)
                .Where(al => al.ActionType == actionType)
                .OrderByDescending(al => al.ActionDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<AuditLog>> GetByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _context.AuditLogs
                .AsNoTracking()
                .Include(al => al.User)
                .Where(al => al.ActionDate.Date >= startDate.Date && al.ActionDate.Date <= endDate.Date)
                .OrderByDescending(al => al.ActionDate)
                .ToListAsync();
        }
    }
}