using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using LoanManagement.BusinessLogic.DTOs.Common;
using LoanManagement.BusinessLogic.DTOs.Request;
using LoanManagement.BusinessLogic.DTOs.Response;
using LoanManagement.BusinessLogic.Interfaces;
using AutoMapper;
using System.Security.Claims;

namespace LoanManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    public class BankAccountController : BaseController
    {
        private readonly IBankAccountService _bankAccountService;

        public BankAccountController(IBankAccountService bankAccountService, IMapper mapper) : base(mapper)
        {
            _bankAccountService = bankAccountService;
        }

        [HttpPost("add")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> Add(BankAccountRequestDto request)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var account = await _bankAccountService.AddBankAccountAsync(userId, request);
            return Ok(new { message = "Bank account added successfully", accountId = account.Id });
        }

        [HttpGet("list")]
        [Authorize(Roles = "Customer")]
        public async Task<ActionResult<IEnumerable<BankAccountResponseDto>>> GetUserAccounts()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var accounts = await _bankAccountService.GetUserBankAccountsAsync(userId);
            var response = _mapper.Map<IEnumerable<BankAccountResponseDto>>(accounts);
            return Ok(response);
        }

        [HttpPut("verify")]
        [Authorize(Roles = "Admin,LoanOfficer")]
        public async Task<IActionResult> Verify(GenericArgument request)
        {
            if (!int.TryParse(request.argument, out int accountId))
                return BadRequest("Invalid account ID");

            var result = await _bankAccountService.VerifyBankAccountAsync(accountId);
            if (!result) return NotFound();
            
            return Ok(new { message = "Account verified successfully" });
        }

        [HttpPut("set-primary")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> SetPrimary(GenericArgument request)
        {
            if (!int.TryParse(request.argument, out int accountId))
                return BadRequest("Invalid account ID");

            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var result = await _bankAccountService.SetPrimaryAccountAsync(userId, accountId);
            if (!result) return NotFound();
            
            return Ok(new { message = "Primary account updated" });
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,Customer")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _bankAccountService.DeleteBankAccountAsync(id);
            if (!result) return NotFound();
            
            return Ok(new { message = "Account deleted successfully" });
        }
    }
}