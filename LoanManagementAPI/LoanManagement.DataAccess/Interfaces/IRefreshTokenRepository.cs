using LoanManagement.DataAccess.Models;

namespace LoanManagement.DataAccess.Interfaces
{
    public interface IRefreshTokenRepository
    {
        Task<RefreshToken> AddAsync(RefreshToken refreshToken);
        Task<RefreshToken?> GetByTokenAsync(string token);
        Task<RefreshToken?> GetActiveByUserIdAsync(int userId);
        Task UpdateAsync(RefreshToken refreshToken);
        Task RevokeAllByUserIdAsync(int userId);
    }
}
