using LoanManagement.DataAccess.Models;
using LoanManagement.BusinessLogic.DTOs.Request;

namespace LoanManagement.BusinessLogic.Interfaces
{
    public interface IUserService
    {
        Task<User> RegisterUserAsync(UserRegistrationDto userDto);
        Task<User> RegisterUserAsync(User user, string password);
        Task<User?> AuthenticateAsync(string email, string password);
        Task<User?> GetUserByIdAsync(int userId);
        Task<User?> GetUserByEmailAsync(string email);
        Task<bool> UpdateUserAsync(int userId, UpdateUserDto updateDto);
        Task<bool> UpdateUserAsync(User user);
        Task<bool> DeactivateUserAsync(int userId);

        Task<IEnumerable<User>> GetAllUsersAsync();
        Task<IEnumerable<EMISchedule>> GetUpcomingEMIsAsync(int userId);
        Task<IEnumerable<EMISchedule>> GetOverdueEMIsAsync(int userId);
    }
}