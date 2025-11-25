using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using LoanManagement.BusinessLogic.Interfaces;
using LoanManagement.BusinessLogic.DTOs.Request;
using LoanManagement.BusinessLogic.DTOs.Response;
using LoanManagement.BusinessLogic.DTOs.Common;
using LoanManagement.BusinessLogic.Security;
using AutoMapper;
using System.Security.Claims;

namespace LoanManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    public class UserController : BaseController
    {
        private readonly IUserService _userService;
        private readonly ILogger<UserController> _logger;
        private readonly LoanManagement.DataAccess.Interfaces.IUserRepository _userRepository;
        private readonly LoanManagement.BusinessLogic.Services.CibilScoreService _cibilScoreService;

        public UserController(IUserService userService, IMapper mapper, ILogger<UserController> logger, LoanManagement.DataAccess.Interfaces.IUserRepository userRepository) : base(mapper)
        {
            _userService = userService;
            _logger = logger;
            _userRepository = userRepository;
            _cibilScoreService = new LoanManagement.BusinessLogic.Services.CibilScoreService();
        }

        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<ActionResult<UserResponseDto>> Register(UserRegistrationDto userDto)
        {
            var user = await _userService.RegisterUserAsync(userDto);
            var response = _mapper.Map<UserResponseDto>(user);
            return Ok(response);
        }

        [HttpGet("all")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<UserResponseDto>>> GetAllUsers()
        {
            var users = await _userService.GetAllUsersAsync();
            var response = _mapper.Map<IEnumerable<UserResponseDto>>(users);
            return Ok(response);
        }

        [HttpGet("profile")]
        [Authorize(Roles = "Admin,LoanOfficer,Customer")]
        public async Task<ActionResult<UserResponseDto>> GetProfile()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            _logger.LogInformation("Getting profile for user: {UserId}", userId);
            
            var user = await _userService.GetUserByIdAsync(userId);
            if (user == null)
            {
                _logger.LogWarning("Profile not found for user: {UserId}", userId);
                return NotFound("User not found.");
            }
            
            var response = _mapper.Map<UserResponseDto>(user);
            return Ok(response);
        }

        [HttpGet("profile/completion")]
        [Authorize(Roles = "Customer,LoanOfficer")]
        public async Task<ActionResult> GetProfileCompletion()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var user = await _userService.GetUserByIdAsync(userId);
            if (user == null) return NotFound();

            int total = 12;
            int filled = 3; // FullName, Email, PhoneNumber always filled
            
            if (!string.IsNullOrEmpty(user.LastName)) filled++;
            if (!string.IsNullOrEmpty(user.FatherName)) filled++;
            if (!string.IsNullOrEmpty(user.Gender)) filled++;
            if (user.DateOfBirth.HasValue) filled++;
            if (!string.IsNullOrEmpty(user.Address)) filled++;
            if (!string.IsNullOrEmpty(user.City)) filled++;
            if (!string.IsNullOrEmpty(user.State)) filled++;
            if (!string.IsNullOrEmpty(user.PinCode)) filled++;
            if (user.EmploymentType.HasValue) filled++;

            var percentage = (filled * 100) / total;
            return Ok(new { percentage, filled, total, isComplete = percentage == 100 });
        }

        [HttpGet("user")]
        [Authorize(Roles = "Admin,LoanOfficer")]
        public async Task<ActionResult<UserResponseDto>> GetById([FromQuery] int userId)
        {
            if (userId <= 0)
                return BadRequest("Valid User ID is required.");

            var user = await _userService.GetUserByIdAsync(userId);
            if (user == null) return NotFound("User not found.");
            
            var response = _mapper.Map<UserResponseDto>(user);
            return Ok(response);
        }

        [HttpPut("profile")]
        [Authorize(Roles = "Admin,LoanOfficer,Customer")]
        public async Task<IActionResult> UpdateProfile(UpdateUserDto updateDto)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            _logger.LogInformation("Updating profile for user: {UserId}", userId);
            
            var result = await _userService.UpdateUserAsync(userId, updateDto);
            if (!result)
            {
                _logger.LogWarning("Profile update failed for user: {UserId}", userId);
                return NotFound();
            }
            
            _logger.LogInformation("Profile updated successfully for user: {UserId}", userId);
            return Ok(new { message = "Profile updated successfully" });
        }

        [HttpPut("profile/complete")]
        [Authorize(Roles = "Customer,LoanOfficer")]
        public async Task<IActionResult> UpdateCompleteProfile()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            _logger.LogInformation("Updating complete profile for user: {UserId}", userId);
            
            var user = await _userService.GetUserByIdAsync(userId);
            if (user == null) return NotFound();

            var form = await Request.ReadFormAsync();
            
            _logger.LogInformation("Form fields received: {Fields}", string.Join(", ", form.Keys));
            
            if (form.ContainsKey("lastName") && !string.IsNullOrEmpty(form["lastName"])) user.LastName = form["lastName"];
            if (form.ContainsKey("fatherName") && !string.IsNullOrEmpty(form["fatherName"])) user.FatherName = form["fatherName"];
            if (form.ContainsKey("gender") && !string.IsNullOrEmpty(form["gender"])) user.Gender = form["gender"];
            if (form.ContainsKey("dateOfBirth") && DateTime.TryParse(form["dateOfBirth"], out var dob)) user.DateOfBirth = dob;
            if (form.ContainsKey("address") && !string.IsNullOrEmpty(form["address"])) user.Address = form["address"];
            if (form.ContainsKey("city") && !string.IsNullOrEmpty(form["city"])) user.City = form["city"];
            if (form.ContainsKey("state") && !string.IsNullOrEmpty(form["state"])) user.State = form["state"];
            if (form.ContainsKey("pinCode") && !string.IsNullOrEmpty(form["pinCode"])) user.PinCode = form["pinCode"];
            if (form.ContainsKey("employmentType") && !string.IsNullOrEmpty(form["employmentType"]))
            {
                try { user.EmploymentType = (LoanManagement.DataAccess.Models.Enums.EmploymentType)Enum.Parse(typeof(LoanManagement.DataAccess.Models.Enums.EmploymentType), form["employmentType"]); }
                catch { _logger.LogWarning("Invalid employmentType value: {Value}", form["employmentType"]); }
            }
            if (form.ContainsKey("companyName") && !string.IsNullOrEmpty(form["companyName"])) user.CompanyName = form["companyName"];
            if (form.ContainsKey("designation") && !string.IsNullOrEmpty(form["designation"])) user.Designation = form["designation"];
            if (form.ContainsKey("monthlySalary") && decimal.TryParse(form["monthlySalary"], out var salary)) user.MonthlySalary = salary;

            var profilePhoto = form.Files.GetFile("profilePhoto");
            if (profilePhoto != null && profilePhoto.Length > 0)
            {
                if (profilePhoto.Length > 2 * 1024 * 1024)
                {
                    return BadRequest(new { message = "Profile photo size must be less than 2MB" });
                }
                using var memoryStream = new MemoryStream();
                await profilePhoto.CopyToAsync(memoryStream);
                user.ProfilePhoto = memoryStream.ToArray();
            }

            user.UpdatedAt = DateTime.UtcNow;
            await _userRepository.UpdateAsync(user);
            
            _logger.LogInformation("Complete profile updated successfully for user: {UserId}", userId);
            return Ok(new { message = "Profile updated successfully" });
        }

        [HttpPut("update")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(UpdateUserWithIdDto updateDto)
        {
            var result = await _userService.UpdateUserAsync(updateDto.UserId, _mapper.Map<UpdateUserDto>(updateDto));
            if (!result) return NotFound();
            
            return NoContent();
        }

        [HttpDelete("delete")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete([FromBody] GenericArgument arg)
        {
            if (arg == null || string.IsNullOrEmpty(arg.argument))
                return BadRequest("User ID is required.");

            if (!int.TryParse(arg.argument, out int userId))
                return BadRequest("Invalid User ID format.");

            var result = await _userService.DeactivateUserAsync(userId);
            if (!result) return NotFound();
            
            return NoContent();
        }

        [HttpGet("cibil-score")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> GetCibilScore()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var user = await _userService.GetUserByIdAsync(userId);
            if (user == null) return NotFound();

            decimal monthlyIncome = user.MonthlySalary ?? 0;
            string employmentType = user.EmploymentType?.ToString() ?? "Salaried";
            double repaymentFactor = 0.8; // Default good repayment history

            var (score, category) = _cibilScoreService.CalculateCibilScore(monthlyIncome, employmentType, repaymentFactor);
            
            return Ok(new { score, category, monthlyIncome, employmentType });
        }

        [HttpGet("bank-account")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> GetBankAccount()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var bankAccount = await _userRepository.GetBankAccountByUserIdAsync(userId);
            if (bankAccount == null) return NotFound(new { message = "No bank account found" });
            
            return Ok(new
            {
                accountNumber = bankAccount.AccountNumber,
                ifscCode = bankAccount.IFSCCode,
                bankName = bankAccount.BankName,
                accountHolderName = bankAccount.AccountHolderName,
                accountType = bankAccount.AccountType.ToString()
            });
        }

        [HttpGet("profile/complete-data")]
        [Authorize(Roles = "Customer,LoanOfficer")]
        public async Task<ActionResult> GetCompleteProfileData()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var user = await _userService.GetUserByIdAsync(userId);
            if (user == null) return NotFound();

            // Calculate completion
            int total = 12;
            int filled = 3;
            if (!string.IsNullOrEmpty(user.LastName)) filled++;
            if (!string.IsNullOrEmpty(user.FatherName)) filled++;
            if (!string.IsNullOrEmpty(user.Gender)) filled++;
            if (user.DateOfBirth.HasValue) filled++;
            if (!string.IsNullOrEmpty(user.Address)) filled++;
            if (!string.IsNullOrEmpty(user.City)) filled++;
            if (!string.IsNullOrEmpty(user.State)) filled++;
            if (!string.IsNullOrEmpty(user.PinCode)) filled++;
            if (user.EmploymentType.HasValue) filled++;
            var percentage = (filled * 100) / total;

            // Get bank account
            var bankAccount = await _userRepository.GetBankAccountByUserIdAsync(userId);

            var response = _mapper.Map<UserResponseDto>(user);
            return Ok(new
            {
                profile = response,
                completion = new { percentage, filled, total, isComplete = percentage == 100 },
                bankAccount = bankAccount != null ? new
                {
                    accountNumber = bankAccount.AccountNumber,
                    ifscCode = bankAccount.IFSCCode,
                    bankName = bankAccount.BankName,
                    accountHolderName = bankAccount.AccountHolderName,
                    accountType = bankAccount.AccountType.ToString()
                } : null
            });
        }
    }
}