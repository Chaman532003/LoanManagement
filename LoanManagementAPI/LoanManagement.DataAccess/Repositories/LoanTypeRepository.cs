using LoanManagement.DataAccess.Data;
using LoanManagement.DataAccess.Models;
using Microsoft.EntityFrameworkCore;

namespace LoanManagement.DataAccess.Repositories
{
    public class LoanTypeRepository
    {
        private readonly LoanManagementDbContext _context;

        public LoanTypeRepository(LoanManagementDbContext context)
        {
            _context = context;
        }

        public async Task<LoanType?> GetByIdAsync(int id)
        {
            return await _context.LoanTypes
                .AsNoTracking()
                .FirstOrDefaultAsync(lt => lt.LoanTypeId == id);
        }

        public async Task<IEnumerable<LoanType>> GetAllAsync()
        {
            return await _context.LoanTypes
                .AsNoTracking()
                .OrderBy(lt => lt.TypeName)
                .ToListAsync();
        }

        public async Task<LoanType> AddAsync(LoanType entity)
        {
            await _context.LoanTypes.AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task UpdateAsync(LoanType entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.LoanTypes
                .AsNoTracking()
                .AnyAsync(lt => lt.LoanTypeId == id);
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.LoanTypes.FindAsync(id);
            if (entity != null)
            {
                _context.LoanTypes.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}