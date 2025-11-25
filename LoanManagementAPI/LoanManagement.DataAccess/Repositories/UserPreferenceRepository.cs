using LoanManagement.DataAccess.Interfaces;
using LoanManagement.DataAccess.Models;
using LoanManagement.DataAccess.Data;
using Microsoft.EntityFrameworkCore;

namespace LoanManagement.DataAccess.Repositories
{
    public class UserPreferenceRepository : IUserPreferenceRepository
    {
        private readonly LoanManagementDbContext _context;

        public UserPreferenceRepository(LoanManagementDbContext context)
        {
            _context = context;
        }

        public async Task<UserPreference?> GetByUserIdAndKeyAsync(int userId, string key)
        {
            return await _context.UserPreferences
                .FirstOrDefaultAsync(p => p.UserId == userId && p.Key == key);
        }

        public async Task<IEnumerable<UserPreference>> GetAllByUserIdAsync(int userId)
        {
            return await _context.UserPreferences
                .Where(p => p.UserId == userId)
                .ToListAsync();
        }

        public async Task<UserPreference> AddAsync(UserPreference preference)
        {
            await _context.UserPreferences.AddAsync(preference);
            await _context.SaveChangesAsync();
            return preference;
        }

        public async Task UpdateAsync(UserPreference preference)
        {
            preference.UpdatedAt = DateTime.UtcNow;
            _context.UserPreferences.Update(preference);
            await _context.SaveChangesAsync();
        }

        public async Task UpsertAsync(int userId, string key, string value)
        {
            var existing = await GetByUserIdAndKeyAsync(userId, key);
            if (existing != null)
            {
                existing.Value = value;
                await UpdateAsync(existing);
            }
            else
            {
                await AddAsync(new UserPreference
                {
                    UserId = userId,
                    Key = key,
                    Value = value,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                });
            }
        }
    }
}
