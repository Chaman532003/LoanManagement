using Microsoft.AspNetCore.Mvc;
using LoanManagement.BusinessLogic.Interfaces;
using LoanManagement.BusinessLogic.DTOs.Response;
using LoanManagement.BusinessLogic.DTOs.Common;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;

namespace LoanManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    public class LoanManagementController : BaseController
    {
        private readonly ILoanManagementService _loanManagementService;

        public LoanManagementController(ILoanManagementService loanManagementService, IMapper mapper) : base(mapper)
        {
            _loanManagementService = loanManagementService;
        }

        [HttpGet("loan")]
        [Authorize(Roles = "Admin,LoanOfficer,Customer")]
        public async Task<ActionResult<LoanDetailsResponseDto>> GetLoanDetails([FromBody] GenericArgument arg)
        {
            if (arg == null || string.IsNullOrEmpty(arg.argument))
                return BadRequest("Loan ID is required.");

            if (!int.TryParse(arg.argument, out int id))
                return BadRequest("Invalid Loan ID format.");

            var loan = await _loanManagementService.GetLoanDetailsAsync(id);
            if (loan == null) return NotFound("Loan not found.");
            
            var response = _mapper.Map<LoanDetailsResponseDto>(loan);
            return Ok(response);
        }

        [HttpGet("user-loans")]
        [Authorize(Roles = "Admin,LoanOfficer,Customer")]
        public async Task<ActionResult<IEnumerable<LoanDetailsResponseDto>>> GetUserLoans([FromBody] GenericArgument arg)
        {
            if (arg == null || string.IsNullOrEmpty(arg.argument))
                return BadRequest("User ID is required.");

            if (!int.TryParse(arg.argument, out int userId))
                return BadRequest("Invalid User ID format.");

            var loans = await _loanManagementService.GetUserLoansAsync(userId);
            var response = _mapper.Map<IEnumerable<LoanDetailsResponseDto>>(loans);
            return Ok(response);
        }

        [HttpPost("close-loan")]
        [Authorize(Roles = "Admin,LoanOfficer")]
        public async Task<IActionResult> CloseLoan([FromBody] GenericArgument arg)
        {
            if (arg == null || string.IsNullOrEmpty(arg.argument))
                return BadRequest("Loan ID is required.");

            if (!int.TryParse(arg.argument, out int id))
                return BadRequest("Invalid Loan ID format.");

            var result = await _loanManagementService.CloseLoanAsync(id);
            if (!result) return NotFound();
            
            return Ok();
        }
    }
}