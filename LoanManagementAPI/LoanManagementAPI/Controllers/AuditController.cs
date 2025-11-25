using Microsoft.AspNetCore.Mvc;
using LoanManagement.BusinessLogic.Interfaces;
using LoanManagement.BusinessLogic.DTOs.Response;
using LoanManagement.BusinessLogic.DTOs.Request;
using LoanManagement.BusinessLogic.DTOs.Common;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;

namespace LoanManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class AuditController : BaseController
    {
        private readonly IAuditService _auditService;

        public AuditController(IAuditService auditService, IMapper mapper) : base(mapper)
        {
            _auditService = auditService;
        }

        [HttpGet("user-logs")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<AuditLogResponseDto>>> GetUserAuditLogs([FromQuery] int userId)
        {
            if (userId <= 0)
                return BadRequest("Valid User ID is required.");

            var logs = await _auditService.GetUserAuditLogsAsync(userId);
            var response = _mapper.Map<IEnumerable<AuditLogResponseDto>>(logs);
            return Ok(response);
        }

        [HttpGet("date-range")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<AuditLogResponseDto>>> GetByDateRange([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
        {
            var logs = await _auditService.GetAuditLogsAsync(startDate, endDate);
            var response = _mapper.Map<IEnumerable<AuditLogResponseDto>>(logs);
            return Ok(response);
        }
    }
}