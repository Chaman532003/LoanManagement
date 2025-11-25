using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using LoanManagement.BusinessLogic.Interfaces;
using LoanManagement.BusinessLogic.DTOs.Request;
using LoanManagement.BusinessLogic.DTOs.Response;
using LoanManagement.BusinessLogic.DTOs.Common;
using AutoMapper;

namespace LoanManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    public class PaymentController : BaseController
    {
        private readonly IPaymentService _paymentService;
        private readonly ILogger<PaymentController> _logger;

        public PaymentController(IPaymentService paymentService, IMapper mapper, ILogger<PaymentController> logger) : base(mapper)
        {
            _paymentService = paymentService;
            _logger = logger;
        }

        [HttpPost("make")]
        [Authorize(Roles = "Customer")]
        public async Task<ActionResult<PaymentResponseDto>> MakePayment(PaymentRequestDto paymentDto)
        {
            var userId = int.Parse(User.FindFirst("sub")?.Value ?? "0");
            _logger.LogInformation("Payment initiated by user: {UserId}", userId);
            
            var mappedDto = _mapper.Map<PaymentDto>(paymentDto);
            var payment = await _paymentService.ProcessPaymentAsync(mappedDto);
            var response = _mapper.Map<PaymentResponseDto>(payment);
            
            _logger.LogInformation("Payment processed successfully: {PaymentId}", payment.LoanPaymentId);
            return Ok(response);
        }

        [HttpPost("process")]
        [Authorize(Roles = "Admin,LoanOfficer")]
        public async Task<ActionResult<PaymentResponseDto>> ProcessPayment(PaymentRequestDto paymentDto)
        {
            var mappedDto = _mapper.Map<PaymentDto>(paymentDto);
            var payment = await _paymentService.ProcessPaymentAsync(mappedDto);
            var response = _mapper.Map<PaymentResponseDto>(payment);
            return Ok(response);
        }

        [HttpGet("payment")]
        [Authorize(Roles = "Admin,LoanOfficer,Customer")]
        public async Task<ActionResult<PaymentResponseDto>> GetById([FromBody] GenericArgument arg)
        {
            if (arg == null || string.IsNullOrEmpty(arg.argument))
                return BadRequest("Payment ID is required.");

            if (!int.TryParse(arg.argument, out int paymentId))
                return BadRequest("Invalid Payment ID format.");

            var payment = await _paymentService.GetPaymentByIdAsync(paymentId);
            if (payment == null) return NotFound("Payment not found.");
            
            var response = _mapper.Map<PaymentResponseDto>(payment);
            return Ok(response);
        }

        [HttpGet("history")]
        [Authorize(Roles = "Customer")]
        public async Task<ActionResult<IEnumerable<PaymentResponseDto>>> GetHistory()
        {
            var userId = int.Parse(User.FindFirst("sub")?.Value ?? "0");
            _logger.LogInformation("Getting payment history for user: {UserId}", userId);
            
            var payments = await _paymentService.GetPaymentHistoryAsync(userId);
            var response = _mapper.Map<IEnumerable<PaymentResponseDto>>(payments);
            return Ok(response);
        }

        [HttpGet("loan-history")]
        [Authorize(Roles = "Admin,LoanOfficer,Customer")]
        public async Task<ActionResult<IEnumerable<PaymentResponseDto>>> GetByLoan([FromBody] GenericArgument arg)
        {
            if (arg == null || string.IsNullOrEmpty(arg.argument))
                return BadRequest("Loan ID is required.");

            if (!int.TryParse(arg.argument, out int loanId))
                return BadRequest("Invalid Loan ID format.");

            var payments = await _paymentService.GetPaymentHistoryAsync(loanId);
            var response = _mapper.Map<IEnumerable<PaymentResponseDto>>(payments);
            return Ok(response);
        }

        [HttpGet("my-loans")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> GetMyLoans()
        {
            var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
            var loans = await _paymentService.GetActiveLoansWithEMIAsync(userId);
            return Ok(loans);
        }

        [HttpGet("all-loans")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> GetAllLoans()
        {
            var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
            var loans = await _paymentService.GetAllLoansWithEMIAsync(userId);
            return Ok(loans);
        }

        [HttpPost("pay-emi")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> PayEMI([FromBody] PayEMIRequest request)
        {
            try
            {
                _logger.LogInformation("PayEMI called with LoanId={LoanId}, EMIScheduleId={EMIScheduleId}, Amount={Amount}, PaymentMode={PaymentMode}", 
                    request.LoanId, request.EMIScheduleId, request.Amount, request.PaymentMode);
                
                if (request == null)
                {
                    _logger.LogWarning("PayEMI request is null");
                    return BadRequest(new { error = "Request body is required" });
                }
                
                if (request.LoanId <= 0 || request.EMIScheduleId <= 0 || request.Amount <= 0)
                {
                    _logger.LogWarning("Invalid request parameters: LoanId={LoanId}, EMIScheduleId={EMIScheduleId}, Amount={Amount}", 
                        request.LoanId, request.EMIScheduleId, request.Amount);
                    return BadRequest(new { error = "Invalid request parameters" });
                }
                
                var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
                await _paymentService.ProcessEMIPaymentAsync(request.LoanId, request.EMIScheduleId, request.Amount, request.PaymentMode, userId);
                _logger.LogInformation("Payment processed successfully for EMI {EMIScheduleId}", request.EMIScheduleId);
                return Ok(new { message = "Payment processed successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing payment for EMI {EMIScheduleId}", request?.EMIScheduleId);
                return BadRequest(new { error = ex.Message });
            }
        }
    }

    public class PayEMIRequest
    {
        public int LoanId { get; set; }
        public int EMIScheduleId { get; set; }
        public decimal Amount { get; set; }
        public string PaymentMode { get; set; } = "Online";
    }
}