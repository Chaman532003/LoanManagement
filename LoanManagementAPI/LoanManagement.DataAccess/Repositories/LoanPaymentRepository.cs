using LoanManagement.DataAccess.Data;
using LoanManagement.DataAccess.Interfaces;
using LoanManagement.DataAccess.Models;
using LoanManagement.DataAccess.Models.Enums;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace LoanManagement.DataAccess.Repositories
{
    public class LoanPaymentRepository : ILoanPaymentRepository
    {
        private readonly LoanManagementDbContext _context;

        public LoanPaymentRepository(LoanManagementDbContext context)
        {
            _context = context;
        }

        public async Task<LoanPayment?> GetByIdAsync(int id)
        {
            return await _context.LoanPayments
                .AsNoTracking()
                .Include(lp => lp.EMISchedule)
                .Include(lp => lp.LoanDetails)
                    .ThenInclude(ld => ld!.LoanApplication)
                        .ThenInclude(la => la!.User)
                .FirstOrDefaultAsync(lp => lp.LoanPaymentId == id);
        }

        public async Task<IEnumerable<LoanPayment>> GetAllAsync()
        {
            return await _context.LoanPayments
                .AsNoTracking()
                .Include(lp => lp.EMISchedule)
                .Include(lp => lp.LoanDetails)
                .OrderByDescending(lp => lp.PaymentDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<LoanPayment>> FindAsync(Expression<Func<LoanPayment, bool>> predicate)
        {
            return await _context.LoanPayments
                .AsNoTracking()
                .Include(lp => lp.EMISchedule)
                .Include(lp => lp.LoanDetails)
                .Where(predicate)
                .OrderByDescending(lp => lp.PaymentDate)
                .ToListAsync();
        }

        public async Task<LoanPayment> AddAsync(LoanPayment entity)
        {
            entity.PaymentDate = DateTime.UtcNow;
            entity.PaymentStatus = PaymentStatus.Paid;
            await _context.LoanPayments.AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task UpdateAsync(LoanPayment entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var payment = await _context.LoanPayments.FindAsync(id);
            if (payment != null)
            {
                _context.LoanPayments.Remove(payment);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.LoanPayments
                .AsNoTracking()
                .AnyAsync(lp => lp.LoanPaymentId == id);
        }

        public async Task<IEnumerable<LoanPayment>> GetByLoanIdAsync(int loanId)
        {
            return await _context.LoanPayments
                .AsNoTracking()
                .Include(lp => lp.EMISchedule)
                .Where(lp => lp.LoanId == loanId)
                .OrderByDescending(lp => lp.PaymentDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<LoanPayment>> GetByEMIIdAsync(int emiId)
        {
            return await _context.LoanPayments
                .AsNoTracking()
                .Include(lp => lp.EMISchedule)
                .Where(lp => lp.EMIId == emiId)
                .OrderByDescending(lp => lp.PaymentDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<LoanPayment>> GetPaymentsByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _context.LoanPayments
                .AsNoTracking()
                .Include(lp => lp.EMISchedule)
                .Include(lp => lp.LoanDetails)
                    .ThenInclude(ld => ld!.LoanApplication)
                        .ThenInclude(la => la!.User)
                .Where(lp => lp.PaymentDate.Date >= startDate.Date && lp.PaymentDate.Date <= endDate.Date)
                .OrderByDescending(lp => lp.PaymentDate)
                .ToListAsync();
        }
    }
}