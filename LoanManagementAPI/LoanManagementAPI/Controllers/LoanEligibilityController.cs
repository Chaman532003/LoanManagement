using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using LoanManagement.BusinessLogic.DTOs.Request;
using LoanManagement.BusinessLogic.DTOs.Response;
using LoanManagement.BusinessLogic.Interfaces;
using AutoMapper;

namespace LoanManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    public class LoanEligibilityController : BaseController
    {
        private readonly ILoanEligibilityService _eligibilityService;

        public LoanEligibilityController(ILoanEligibilityService eligibilityService, IMapper mapper) : base(mapper)
        {
            _eligibilityService = eligibilityService;
        }

        [HttpPost("check")]
        public async Task<ActionResult<LoanEligibilityResponseDto>> CheckEligibility(LoanEligibilityRequestDto request)
        {
            var userId = int.Parse(User.FindFirst("sub")?.Value ?? "0");
            var eligibility = await _eligibilityService.CalculateEligibilityAsync(userId, request);
            return Ok(eligibility);
        }

        [HttpPost("calculate-emi")]
        public IActionResult CalculateEMI(EMICalculatorRequestDto request)
        {
            var emi = _eligibilityService.CalculateEMI(request.LoanAmount, request.InterestRate, request.TenureMonths);
            return Ok(new { emi, totalAmount = emi * request.TenureMonths });
        }

        [HttpPut("update-credit-score")]
        public async Task<IActionResult> UpdateCreditScore()
        {
            var userId = int.Parse(User.FindFirst("sub")?.Value ?? "0");
            var score = await _eligibilityService.CalculateCreditScoreAsync(userId);
            return Ok(new { creditScore = score, message = "Credit score updated" });
        }
    }
}