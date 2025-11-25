using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using LoanManagement.BusinessLogic.Interfaces;
using LoanManagement.BusinessLogic.DTOs.Request;
using LoanManagement.BusinessLogic.DTOs.Response;
using LoanManagement.BusinessLogic.DTOs.Common;
using AutoMapper;
using System.Security.Claims;
using Microsoft.AspNetCore.SignalR;
using LoanManagementAPI.Hubs;
using LoanManagement.DataAccess.Models;

namespace LoanManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    public class LoanApplicationController : BaseController
    {
        private readonly ILoanApplicationService _loanApplicationService;
        private readonly ILogger<LoanApplicationController> _logger;
        private readonly IHubContext<NotificationHub> _hubContext;

        public LoanApplicationController(ILoanApplicationService loanApplicationService, IMapper mapper, ILogger<LoanApplicationController> logger, IHubContext<NotificationHub> hubContext) : base(mapper)
        {
            _loanApplicationService = loanApplicationService;
            _logger = logger;
            _hubContext = hubContext;
        }

        [HttpPost("apply")]
        [Authorize(Roles = "Customer")]
        public async Task<ActionResult<LoanApplicationResponseDto>> Apply(LoanApplicationRequestDto requestDto)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                _logger.LogInformation("Loan application submitted by user: {UserId}, Amount: {Amount}", userId, requestDto.RequestedAmount);
                
                // Map directly to LoanApplication and set userId
                var application = _mapper.Map<LoanApplication>(requestDto);
                application.UserId = userId;
                
                var result = await _loanApplicationService.SubmitApplicationAsync(application);
                var response = _mapper.Map<LoanApplicationResponseDto>(result);
                
                _logger.LogInformation("Loan application created with ID: {ApplicationId}", result.LoanApplicationId);

                await _hubContext.Clients.All.SendAsync("NewApplication", "New loan application received");
                
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error applying for loan: {Message}", ex.Message);
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpPost("submit")]
        [Authorize(Roles = "Customer")]
        public async Task<ActionResult<LoanApplicationResponseDto>> Submit(LoanApplicationRequestDto requestDto)
        {
            var application = await _loanApplicationService.SubmitApplicationAsync(requestDto.UserId, _mapper.Map<LoanApplicationDto>(requestDto));
            var response = _mapper.Map<LoanApplicationResponseDto>(application);
            return Ok(response);
        }

        [HttpPost("approve")]
        [Authorize(Roles = "Admin,LoanOfficer")]
        public async Task<IActionResult> Approve(LoanApprovalDto approvalDto)
        {
            var application = await _loanApplicationService.GetApplicationByIdAsync(approvalDto.LoanApplicationId);
            if (application == null) return NotFound();

            var result = await _loanApplicationService.ApproveApplicationAsync(approvalDto);
            if (!result) return NotFound();

            await _hubContext.Clients.All.SendAsync("ApplicationStatusUpdated", $"Loan application approved! Amount: ₹{approvalDto.SanctionedAmount:N0}");
            
            return Ok();
        }

        [HttpPost("reject")]
        [Authorize(Roles = "Admin,LoanOfficer")]
        public async Task<IActionResult> Reject(LoanRejectionWithIdDto rejectionDto)
        {
            var result = await _loanApplicationService.RejectApplicationAsync(rejectionDto.LoanApplicationId, rejectionDto.Remarks);
            if (!result) return NotFound();

            await _hubContext.Clients.All.SendAsync("ApplicationStatusUpdated", $"Loan application rejected. Reason: {rejectionDto.Remarks}");
            
            return Ok();
        }

        [HttpGet("application")]
        [Authorize(Roles = "Admin,LoanOfficer,Customer")]
        public async Task<ActionResult<LoanApplicationResponseDto>> GetById([FromQuery] int applicationId)
        {
            if (applicationId <= 0)
                return BadRequest("Valid Application ID is required.");

            var application = await _loanApplicationService.GetApplicationByIdAsync(applicationId);
            if (application == null) return NotFound("Application not found.");
            
            var response = _mapper.Map<LoanApplicationResponseDto>(application);
            return Ok(response);
        }

        [HttpGet("my-applications")]
        [Authorize(Roles = "Customer")]
        public async Task<ActionResult<IEnumerable<LoanApplicationResponseDto>>> GetMyApplications()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var applications = await _loanApplicationService.GetApplicationsByUserAsync(userId);
            var response = _mapper.Map<IEnumerable<LoanApplicationResponseDto>>(applications);
            return Ok(response);
        }

        [HttpGet("user-applications")]
        [Authorize(Roles = "Admin,LoanOfficer")]
        public async Task<ActionResult<IEnumerable<LoanApplicationResponseDto>>> GetByUser([FromQuery] int userId)
        {
            if (userId <= 0)
                return BadRequest("Valid User ID is required.");

            var applications = await _loanApplicationService.GetApplicationsByUserAsync(userId);
            var response = _mapper.Map<IEnumerable<LoanApplicationResponseDto>>(applications);
            return Ok(response);
        }

        [HttpGet("pending")]
        [Authorize(Roles = "Admin,LoanOfficer")]
        public async Task<ActionResult<IEnumerable<LoanApplicationResponseDto>>> GetPending()
        {
            var applications = await _loanApplicationService.GetPendingApplicationsAsync();
            var response = _mapper.Map<IEnumerable<LoanApplicationResponseDto>>(applications);
            return Ok(response);
        }

        [HttpGet("all")]
        [Authorize(Roles = "Admin,LoanOfficer")]
        public async Task<ActionResult<IEnumerable<LoanApplicationResponseDto>>> GetAll()
        {
            var applications = await _loanApplicationService.GetAllApplicationsAsync();
            var response = _mapper.Map<IEnumerable<LoanApplicationResponseDto>>(applications);
            return Ok(response);
        }
    }
}