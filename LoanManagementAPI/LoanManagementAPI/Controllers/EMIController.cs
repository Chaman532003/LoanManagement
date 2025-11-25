using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using LoanManagement.BusinessLogic.DTOs.Response;
using LoanManagement.BusinessLogic.Interfaces;
using AutoMapper;

namespace LoanManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    public class EMIController : BaseController
    {
        private readonly IEMIScheduleService _emiService;
        private readonly ILogger<EMIController> _logger;

        public EMIController(IEMIScheduleService emiService, IMapper mapper, ILogger<EMIController> logger) : base(mapper)
        {
            _emiService = emiService;
            _logger = logger;
        }

        [HttpGet("schedule/{loanId}")]
        public async Task<ActionResult<IEnumerable<EMIScheduleResponseDto>>> GetSchedule(int loanId)
        {
            _logger.LogInformation("Getting EMI schedule for loan: {LoanId}", loanId);
            var schedule = await _emiService.GetEMIScheduleAsync(loanId);
            var response = _mapper.Map<IEnumerable<EMIScheduleResponseDto>>(schedule);
            return Ok(response);
        }

        [HttpGet("upcoming")]
        public async Task<ActionResult<IEnumerable<EMIScheduleResponseDto>>> GetUpcoming()
        {
            var userId = int.Parse(User.FindFirst("sub")?.Value ?? "0");
            _logger.LogInformation("Getting upcoming EMIs for user: {UserId}", userId);
            
            var upcomingEMIs = await _emiService.GetUpcomingEMIsAsync(userId);
            var response = _mapper.Map<IEnumerable<EMIScheduleResponseDto>>(upcomingEMIs);
            return Ok(response);
        }

        [HttpGet("overdue")]
        public async Task<ActionResult<IEnumerable<EMIScheduleResponseDto>>> GetOverdue()
        {
            var userId = int.Parse(User.FindFirst("sub")?.Value ?? "0");
            _logger.LogInformation("Getting overdue EMIs for user: {UserId}", userId);
            
            var overdueEMIs = await _emiService.GetOverdueEMIsAsync(userId);
            var response = _mapper.Map<IEnumerable<EMIScheduleResponseDto>>(overdueEMIs);
            return Ok(response);
        }
    }
}