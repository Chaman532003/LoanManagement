using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using LoanManagement.BusinessLogic.Interfaces;
using LoanManagement.DataAccess.Interfaces;
using LoanManagement.DataAccess.Repositories;
using LoanManagement.DataAccess.Models;
using LoanManagement.BusinessLogic.DTOs.Request;
using LoanManagement.BusinessLogic.DTOs.Response;
using AutoMapper;
using LoanManagement.BusinessLogic.Security;
using System.Security.Claims;

namespace LoanManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class AdminController : BaseController
    {
        private readonly IUserService _userService;
        private readonly IUserRepository _userRepository;
        private readonly LoanTypeRepository _loanTypeRepository;
        private readonly IAuditService _auditService;
        private readonly ILogger<AdminController> _logger;

        public AdminController(IUserService userService, IUserRepository userRepository, LoanTypeRepository loanTypeRepository, IAuditService auditService, IMapper mapper, ILogger<AdminController> logger) : base(mapper)
        {
            _userService = userService;
            _userRepository = userRepository;
            _loanTypeRepository = loanTypeRepository;
            _auditService = auditService;
            _logger = logger;
        }

        [HttpGet("users")]
        public async Task<ActionResult<IEnumerable<UserResponseDto>>> GetAllUsers()
        {
            var users = await _userRepository.GetAllWithRolesAsync();
            var response = _mapper.Map<IEnumerable<UserResponseDto>>(users);
            return Ok(response);
        }

        [HttpPost("loan-officer")]
        public async Task<ActionResult<UserResponseDto>> CreateLoanOfficer([FromBody] CreateLoanOfficerDto dto)
        {
            var user = new User
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                PasswordHash = PasswordHasher.HashPassword(dto.Password),
                RoleId = 2, // LoanOfficer
                IsActive = true,

            };

            var created = await _userRepository.AddAsync(user);
            await _auditService.LogActionAsync("LoanOfficerCreated", GetCurrentUserId(), $"Created loan officer: {user.Email}");
            
            var response = _mapper.Map<UserResponseDto>(created);
            return Ok(response);
        }

        [HttpGet("audit-logs")]
        public async Task<ActionResult> GetAuditLogs()
        {
            var logs = await _auditService.GetAuditLogsAsync();
            var response = logs.Select(log => new
            {
                log.LogId,
                log.ActionType,
                log.Description,
                log.PerformedBy,
                PerformedByName = log.User != null ? $"{log.User.FirstName} {log.User.LastName}" : "System",
                log.ActionDate
            });
            return Ok(response);
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(userIdClaim, out var userId) ? userId : 0;
        }

        [HttpPost("loantype")]
        public async Task<ActionResult> CreateLoanType([FromBody] LoanTypeDto dto)
        {
            var loanType = new LoanType
            {
                TypeName = dto.Name,
                Description = dto.Description,
                InterestRate = dto.InterestRate,
                MinTenureMonths = dto.MinTenure,
                MaxTenureMonths = dto.MaxTenure,
                MinAmount = dto.MinAmount,
                MaxAmount = dto.MaxAmount,
                ProcessingFee = dto.ProcessingFee,
                IsActive = dto.IsActive
            };

            var created = await _loanTypeRepository.AddAsync(loanType);
            await _auditService.LogActionAsync("LoanTypeCreated", GetCurrentUserId(), $"Created loan type: {loanType.TypeName}");
            return Ok(created);
        }

        [HttpPut("loantype/{id}")]
        public async Task<ActionResult> UpdateLoanType(int id, [FromBody] LoanTypeDto dto)
        {
            var loanType = await _loanTypeRepository.GetByIdAsync(id);
            if (loanType == null) return NotFound();

            loanType.TypeName = dto.Name;
            loanType.Description = dto.Description;
            loanType.InterestRate = dto.InterestRate;
            loanType.MinTenureMonths = dto.MinTenure;
            loanType.MaxTenureMonths = dto.MaxTenure;
            loanType.MinAmount = dto.MinAmount;
            loanType.MaxAmount = dto.MaxAmount;
            loanType.ProcessingFee = dto.ProcessingFee;
            loanType.IsActive = dto.IsActive;
            loanType.UpdatedAt = DateTime.Now;

            await _loanTypeRepository.UpdateAsync(loanType);
            await _auditService.LogActionAsync("LoanTypeUpdated", GetCurrentUserId(), $"Updated loan type: {loanType.TypeName}");
            return Ok(loanType);
        }

        [HttpDelete("loantype/{id}")]
        public async Task<ActionResult> DeleteLoanType(int id)
        {
            var loanType = await _loanTypeRepository.GetByIdAsync(id);
            if (loanType == null) return NotFound();

            await _loanTypeRepository.DeleteAsync(id);
            await _auditService.LogActionAsync("LoanTypeDeleted", GetCurrentUserId(), $"Deleted loan type: {loanType.TypeName}");
            return Ok();
        }
    }
}
