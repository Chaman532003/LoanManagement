using LoanManagement.DataAccess.Models;

namespace LoanManagement.DataAccess.Interfaces
{
    public interface IUserPreferenceRepository
    {
        Task<UserPreference?> GetByUserIdAndKeyAsync(int userId, string key);
        Task<IEnumerable<UserPreference>> GetAllByUserIdAsync(int userId);
        Task<UserPreference> AddAsync(UserPreference preference);
        Task UpdateAsync(UserPreference preference);
        Task UpsertAsync(int userId, string key, string value);
    }
}
