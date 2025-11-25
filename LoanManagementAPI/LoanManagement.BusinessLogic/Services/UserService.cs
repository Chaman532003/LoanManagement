using AutoMapper;
using LoanManagement.BusinessLogic.Interfaces;
using LoanManagement.DataAccess.Interfaces;
using LoanManagement.DataAccess.Models;
using LoanManagement.BusinessLogic.DTOs.Request;
using LoanManagement.BusinessLogic.Security;
using Microsoft.Extensions.Logging;

namespace LoanManagement.BusinessLogic.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        // private readonly IFraudDetectionService _fraudDetectionService;
        private readonly IMapper _mapper;
        private readonly ILogger<UserService> _logger;

        public UserService(IUserRepository userRepository, IMapper mapper, ILogger<UserService> logger)
        {
            _userRepository = userRepository;
            // _fraudDetectionService = fraudDetectionService;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<User> RegisterUserAsync(UserRegistrationDto userDto)
        {

            
            var user = _mapper.Map<User>(userDto);
            user.PasswordHash = PasswordHasher.HashPassword(userDto.Password);
            
            return await _userRepository.AddAsync(user);
        }

        public async Task<User> RegisterUserAsync(User user, string password)
        {
            _logger.LogInformation("Registering new user: {Email}", user.Email);
            
            if (string.IsNullOrEmpty(user.PasswordHash))
            {
                user.PasswordHash = PasswordHasher.HashPassword(password);
            }
            var result = await _userRepository.AddAsync(user);
            
            _logger.LogInformation("User registered successfully with ID: {UserId}", result.UserId);
            return result;
        }

        public async Task<User?> AuthenticateAsync(string email, string password)
        {
            _logger.LogDebug("Authenticating user: {Email}", email);
            
            var user = await _userRepository.GetByEmailAsync(email);
            if (user != null && PasswordHasher.VerifyPassword(password, user.PasswordHash))
            {
                _logger.LogInformation("Authentication successful for user: {UserId}", user.UserId);
                return user;
            }
            
            _logger.LogWarning("Authentication failed for email: {Email}", email);
            return null;
        }

        public async Task<User?> GetUserByIdAsync(int userId)
        {
            return await _userRepository.GetByIdAsync(userId);
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            return await _userRepository.GetByEmailAsync(email);
        }

        public async Task<bool> UpdateUserAsync(int userId, UpdateUserDto updateDto)
        {
            var existingUser = await _userRepository.GetByIdAsync(userId);
            if (existingUser == null) return false;

            _mapper.Map(updateDto, existingUser);
            await _userRepository.UpdateAsync(existingUser);
            return true;
        }

        public async Task<bool> UpdateUserAsync(User user)
        {
            await _userRepository.UpdateAsync(user);
            return true;
        }

        public async Task<bool> DeactivateUserAsync(int userId)
        {
            await _userRepository.DeleteAsync(userId);
            return true;
        }



        public async Task<IEnumerable<User>> GetAllUsersAsync()
        {
            return await _userRepository.GetAllAsync();
        }

        public async Task<IEnumerable<EMISchedule>> GetUpcomingEMIsAsync(int userId)
        {
            // Placeholder - should be moved to EMIScheduleService
            return new List<EMISchedule>();
        }

        public async Task<IEnumerable<EMISchedule>> GetOverdueEMIsAsync(int userId)
        {
            // Placeholder - should be moved to EMIScheduleService
            return new List<EMISchedule>();
        }
    }
}