using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using LoanManagement.BusinessLogic.DTOs.Common;
using LoanManagement.BusinessLogic.DTOs.Request;
using LoanManagement.BusinessLogic.DTOs.Response;
using LoanManagement.BusinessLogic.Interfaces;
using LoanManagement.BusinessLogic.Security;
using LoanManagement.DataAccess.Models;
using System.Security.Claims;

namespace LoanManagementAPI.Controllers
{
    [Route("api/[controller]")]
    public class AuthController : BaseController
    {
        private readonly IUserService _userService;
        private readonly IConfiguration _configuration;
        private readonly ILogger<AuthController> _logger;
        private readonly LoanManagement.DataAccess.Interfaces.IUserRepository _userRepository;

        public AuthController(AutoMapper.IMapper mapper, IUserService userService, IConfiguration configuration, ILogger<AuthController> logger, LoanManagement.DataAccess.Interfaces.IUserRepository userRepository) : base(mapper)
        {
            _userService = userService;
            _configuration = configuration;
            _logger = logger;
            _userRepository = userRepository;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequestDto request)
        {
            _logger.LogInformation("Login attempt for email: {Email}", request.Email);
            
            var user = await _userService.GetUserByEmailAsync(request.Email);
            if (user == null)
            {
                _logger.LogWarning("User not found for email: {Email}", request.Email);
                return Unauthorized(new { message = "Invalid credentials" });
            }
            
            _logger.LogInformation("User found. Stored hash: {Hash}, Verifying password...", user.PasswordHash);
            var isPasswordValid = PasswordHasher.VerifyPassword(request.Password, user.PasswordHash);
            _logger.LogInformation("Password verification result: {Result}", isPasswordValid);
            
            if (!isPasswordValid)
            {
                _logger.LogWarning("Password verification failed for email: {Email}", request.Email);
                return Unauthorized(new { message = "Invalid credentials" });
            }

            var token = JwtService.GenerateToken(user, 
                _configuration["Jwt:SecretKey"]!, 
                _configuration["Jwt:Issuer"]!, 
                _configuration["Jwt:Audience"]!);

            var refreshToken = JwtService.GenerateRefreshToken();
            var refreshTokenEntity = new RefreshToken
            {
                Token = refreshToken,
                UserId = user.UserId,
                ExpiresAt = DateTime.UtcNow.AddDays(7),
                CreatedAt = DateTime.UtcNow,
                IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString(),
                UserAgent = Request.Headers["User-Agent"].ToString()
            };

            await _userRepository.AddRefreshTokenAsync(refreshTokenEntity);

            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None,
                Path = "/",
                Expires = DateTime.UtcNow.AddHours(1)
            };

            var refreshCookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None,
                Path = "/",
                Expires = DateTime.UtcNow.AddDays(7)
            };

            Response.Cookies.Append("jwt", token, cookieOptions);
            Response.Cookies.Append("refreshToken", refreshToken, refreshCookieOptions);
            _logger.LogInformation("Successful login for user: {UserId}", user.UserId);
            
            var userWithRole = await _userRepository.GetByIdAsync(user.UserId);
            var roleName = userWithRole?.Role?.RoleName.ToString() ?? "Customer";
            _logger.LogInformation("User role from DB: {Role}, RoleId: {RoleId}", roleName, userWithRole?.RoleId);
            
            return Ok(new { message = "Login successful", user = new { user.UserId, FullName = $"{user.FirstName} {user.LastName}".Trim(), user.Email, role = roleName } });
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequestDto request)
        {
            try
            {
                _logger.LogInformation("Registration attempt for email: {Email}", request.Email);
                
                var existingUser = await _userService.GetUserByEmailAsync(request.Email);
                if (existingUser != null)
                {
                    _logger.LogWarning("Registration failed - email already exists: {Email}", request.Email);
                    return BadRequest(new { message = "Email already exists" });
                }

                var nameParts = request.FullName.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                var user = new User
                {
                    FirstName = nameParts.Length > 0 ? nameParts[0] : "User",
                    LastName = nameParts.Length > 1 ? string.Join(" ", nameParts.Skip(1)) : "",
                    Email = request.Email,
                    PhoneNumber = request.PhoneNumber,
                    PasswordHash = PasswordHasher.HashPassword(request.Password),
                    RoleId = 3,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true,

                };

                await _userService.RegisterUserAsync(user, request.Password);
                _logger.LogInformation("User registered successfully: {Email}", request.Email);
                return Ok(new { message = "Registration successful" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Registration failed for email: {Email}", request.Email);
                return StatusCode(500, new { message = "Registration failed" });
            }
        }

        [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            await _userRepository.RevokeAllRefreshTokensAsync(userId);

            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None,
                Path = "/",
                Expires = DateTime.UtcNow.AddDays(-1)
            };

            Response.Cookies.Delete("jwt", cookieOptions);
            Response.Cookies.Delete("refreshToken", cookieOptions);
            return Ok(new { message = "Logged out successfully" });
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> RefreshToken()
        {
            var refreshToken = Request.Cookies["refreshToken"];
            if (string.IsNullOrEmpty(refreshToken))
            {
                return Unauthorized(new { message = "Refresh token not found" });
            }

            var storedToken = await _userRepository.GetRefreshTokenAsync(refreshToken);
            if (storedToken == null)
            {
                return Unauthorized(new { message = "Invalid or expired refresh token" });
            }

            var newAccessToken = JwtService.GenerateToken(storedToken.User,
                _configuration["Jwt:SecretKey"]!,
                _configuration["Jwt:Issuer"]!,
                _configuration["Jwt:Audience"]!);

            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None,
                Path = "/",
                Expires = DateTime.UtcNow.AddHours(1)
            };

            Response.Cookies.Append("jwt", newAccessToken, cookieOptions);
            
            storedToken.LastUsedAt = DateTime.UtcNow;
            await _userRepository.UpdateAsync(storedToken.User);

            return Ok(new { message = "Token refreshed successfully" });
        }

        [HttpGet("verify")]
        [Authorize]
        public IActionResult VerifyToken()
        {
            return Ok(new { message = "Token is valid", userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value });
        }
    }
}
