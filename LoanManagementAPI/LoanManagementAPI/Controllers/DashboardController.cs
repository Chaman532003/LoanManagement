using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using LoanManagement.BusinessLogic.Interfaces;
using System.Security.Claims;
using System.Linq;

namespace LoanManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DashboardController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly ILoanApplicationService _loanApplicationService;
        private readonly IPaymentService _paymentService;
        private readonly ISupportService _supportService;
        private readonly ILoanTypeService _loanTypeService;
        private readonly INotificationService _notificationService;

        public DashboardController(
            IUserService userService,
            ILoanApplicationService loanApplicationService,
            IPaymentService paymentService,
            ISupportService supportService,
            ILoanTypeService loanTypeService,
            INotificationService notificationService)
        {
            _userService = userService;
            _loanApplicationService = loanApplicationService;
            _paymentService = paymentService;
            _supportService = supportService;
            _loanTypeService = loanTypeService;
            _notificationService = notificationService;
        }

        [HttpGet]
        public async Task<IActionResult> GetDashboardData()
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (!int.TryParse(userIdClaim, out int userId))
                {
                    return Unauthorized(new { message = "User not authenticated" });
                }

                // Get user first
                var user = await _userService.GetUserByIdAsync(userId);
                if (user == null)
                {
                    return NotFound(new { message = "User not found" });
                }

                // Calculate profile completion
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
                var profileCompletion = new { percentage, filled, total, isComplete = percentage == 100 };

                // Calculate CIBIL score
                var cibilScoreService = new LoanManagement.BusinessLogic.Services.CibilScoreService();
                decimal monthlyIncome = user.MonthlySalary ?? 0;
                string employmentType = user.EmploymentType?.ToString() ?? "Salaried";
                double repaymentFactor = 0.8;
                var (score, category) = cibilScoreService.CalculateCibilScore(monthlyIncome, employmentType, repaymentFactor);
                var cibilScore = new { score, category, monthlyIncome, employmentType };

                // Get other data with error handling
                var applications = new List<object>();
                var loans = new List<object>();
                var tickets = new List<object>();
                var loanTypes = new List<object>();

                try
                {
                    var applicationsResult = await _loanApplicationService.GetApplicationsByUserAsync(userId);
                    applications = applicationsResult?.ToList<object>() ?? new List<object>();
                }
                catch (Exception ex)
                {
                    // Log error but continue
                    Console.WriteLine($"Error loading applications: {ex.Message}");
                }

                try
                {
                    var loansResult = await _paymentService.GetAllLoansWithEMIAsync(userId);
                    loans = loansResult?.ToList<object>() ?? new List<object>();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error loading loans: {ex.Message}");
                }

                try
                {
                    var ticketsResult = await _supportService.GetUserTicketsAsync(userId);
                    tickets = ticketsResult?.ToList<object>() ?? new List<object>();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error loading tickets: {ex.Message}");
                }

                try
                {
                    var loanTypesResult = await _loanTypeService.GetAllLoanTypesAsync();
                    loanTypes = loanTypesResult?.ToList<object>() ?? new List<object>();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error loading loan types: {ex.Message}");
                }


                
                var result = new
                {
                    user,
                    profileCompletion,
                    loanApplications = applications,
                    loans = loans,
                    cibilScore,
                    supportTickets = tickets,
                    loanTypes = loanTypes
                };

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to load dashboard data", error = ex.Message, stackTrace = ex.StackTrace });
            }
        }
    }
}