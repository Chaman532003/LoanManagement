using AutoMapper;
using LoanManagement.BusinessLogic.DTOs.Request;
using LoanManagement.BusinessLogic.Services;
using LoanManagement.DataAccess.Interfaces;
using LoanManagement.DataAccess.Models;
using Microsoft.Extensions.Logging;
using Moq;

namespace LoanManagement.Tests.Services
{
    public class UserServiceTests
    {
        private readonly Mock<IUserRepository> _mockUserRepository;
        private readonly Mock<IMapper> _mockMapper;
        private readonly Mock<ILogger<UserService>> _mockLogger;
        private readonly UserService _userService;

        public UserServiceTests()
        {
            _mockUserRepository = new Mock<IUserRepository>();
            _mockMapper = new Mock<IMapper>();
            _mockLogger = new Mock<ILogger<UserService>>();
            _userService = new UserService(_mockUserRepository.Object, _mockMapper.Object, _mockLogger.Object);
        }

        [Fact]
        public async Task RegisterUserAsync_WithUserDto_ShouldReturnUser()
        {
            var userDto = new UserRegistrationDto { Email = "test@example.com", Password = "password123" };
            var user = new User { UserId = 1, Email = "test@example.com" };
            
            _mockMapper.Setup(m => m.Map<User>(userDto)).Returns(user);
            _mockUserRepository.Setup(r => r.AddAsync(It.IsAny<User>())).ReturnsAsync(user);

            var result = await _userService.RegisterUserAsync(userDto);

            Assert.NotNull(result);
            Assert.Equal(user.Email, result.Email);
            _mockUserRepository.Verify(r => r.AddAsync(It.IsAny<User>()), Times.Once);
        }

        [Fact]
        public async Task AuthenticateAsync_WithInvalidEmail_ShouldReturnNull()
        {
            var email = "invalid@example.com";
            var password = "password123";
            
            _mockUserRepository.Setup(r => r.GetByEmailAsync(email)).ReturnsAsync((User?)null);

            var result = await _userService.AuthenticateAsync(email, password);

            Assert.Null(result);
            _mockUserRepository.Verify(r => r.GetByEmailAsync(email), Times.Once);
        }

        [Fact]
        public async Task GetUserByIdAsync_WithValidId_ShouldReturnUser()
        {
            var userId = 1;
            var user = new User { UserId = userId, Email = "test@example.com" };
            
            _mockUserRepository.Setup(r => r.GetByIdAsync(userId)).ReturnsAsync(user);

            var result = await _userService.GetUserByIdAsync(userId);

            Assert.NotNull(result);
            Assert.Equal(userId, result.UserId);
            _mockUserRepository.Verify(r => r.GetByIdAsync(userId), Times.Once);
        }

        [Fact]
        public async Task UpdateUserAsync_WithInvalidUserId_ShouldReturnFalse()
        {
            var userId = 999;
            var updateDto = new UpdateUserDto { FirstName = "Updated" };
            
            _mockUserRepository.Setup(r => r.GetByIdAsync(userId)).ReturnsAsync((User?)null);

            var result = await _userService.UpdateUserAsync(userId, updateDto);

            Assert.False(result);
            _mockUserRepository.Verify(r => r.GetByIdAsync(userId), Times.Once);
        }

        [Fact]
        public async Task DeactivateUserAsync_ShouldReturnTrue()
        {
            var userId = 1;
            
            _mockUserRepository.Setup(r => r.DeleteAsync(userId)).Returns(Task.CompletedTask);

            var result = await _userService.DeactivateUserAsync(userId);

            Assert.True(result);
            _mockUserRepository.Verify(r => r.DeleteAsync(userId), Times.Once);
        }
    }
}