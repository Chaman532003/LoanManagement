using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using LoanManagement.DataAccess.Data;
using LoanManagement.DataAccess.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace LoanManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin,LoanOfficer")]
    public class LoanDetailsController : ControllerBase
    {
        private readonly LoanManagementDbContext _context;

        public LoanDetailsController(LoanManagementDbContext context)
        {
            _context = context;
        }

        [HttpGet("active")]
        public async Task<IActionResult> GetActiveLoans()
        {
            var loans = await _context.LoanDetails
                .Include(l => l.LoanApplication)
                    .ThenInclude(a => a.User)
                .Include(l => l.LoanApplication)
                    .ThenInclude(a => a.LoanType)
                .Where(l => l.LoanStatus == LoanStatus.Active)
                .Select(l => new
                {
                    l.LoanId,
                    UserName = l.LoanApplication!.User!.FirstName + " " + l.LoanApplication.User.LastName,
                    LoanTypeName = l.LoanApplication.LoanType!.TypeName,
                    l.SanctionedAmount,
                    l.InterestRate,
                    TenureMonths = l.LoanApplication.TenureMonths
                })
                .ToListAsync();

            return Ok(loans);
        }
    }
}
