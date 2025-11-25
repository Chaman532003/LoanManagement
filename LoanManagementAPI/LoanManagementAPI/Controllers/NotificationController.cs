using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using LoanManagement.BusinessLogic.Interfaces;
using LoanManagement.BusinessLogic.DTOs.Response;
using LoanManagement.BusinessLogic.DTOs.Common;
using AutoMapper;

namespace LoanManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    public class NotificationController : BaseController
    {
        private readonly INotificationService _notificationService;
        private readonly ILogger<NotificationController> _logger;

        public NotificationController(INotificationService notificationService, IMapper mapper, ILogger<NotificationController> logger) : base(mapper)
        {
            _notificationService = notificationService;
            _logger = logger;
        }

        [HttpGet]
        [Authorize(Roles = "Admin,LoanOfficer,Customer")]
        public async Task<ActionResult<IEnumerable<NotificationResponseDto>>> GetNotifications()
        {
            var userId = int.Parse(User.FindFirst("sub")?.Value ?? "0");
            _logger.LogInformation("Getting notifications for user: {UserId}", userId);
            
            var notifications = await _notificationService.GetUserNotificationsAsync(userId);
            var response = _mapper.Map<IEnumerable<NotificationResponseDto>>(notifications);
            return Ok(response);
        }

        [HttpGet("user-notifications")]
        [Authorize(Roles = "Admin,LoanOfficer")]
        public async Task<ActionResult<IEnumerable<NotificationResponseDto>>> GetUserNotifications([FromBody] GenericArgument arg)
        {
            if (arg == null || string.IsNullOrEmpty(arg.argument))
                return BadRequest("User ID is required.");

            if (!int.TryParse(arg.argument, out int userId))
                return BadRequest("Invalid User ID format.");

            var notifications = await _notificationService.GetUserNotificationsAsync(userId);
            var response = _mapper.Map<IEnumerable<NotificationResponseDto>>(notifications);
            return Ok(response);
        }

        [HttpGet("unread-notifications")]
        [Authorize(Roles = "Admin,LoanOfficer,Customer")]
        public async Task<ActionResult<IEnumerable<NotificationResponseDto>>> GetUnreadNotifications([FromBody] GenericArgument arg)
        {
            if (arg == null || string.IsNullOrEmpty(arg.argument))
                return BadRequest("User ID is required.");

            if (!int.TryParse(arg.argument, out int userId))
                return BadRequest("Invalid User ID format.");

            var notifications = await _notificationService.GetUnreadNotificationsAsync(userId);
            var response = _mapper.Map<IEnumerable<NotificationResponseDto>>(notifications);
            return Ok(response);
        }

        [HttpPut("mark-read/{id}")]
        [Authorize(Roles = "Admin,LoanOfficer,Customer")]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            _logger.LogInformation("Marking notification as read: {NotificationId}", id);
            
            var result = await _notificationService.MarkAsReadAsync(id);
            if (!result) return NotFound();
            
            return Ok(new { message = "Notification marked as read" });
        }

        [HttpPost("mark-read")]
        [Authorize(Roles = "Admin,LoanOfficer,Customer")]
        public async Task<IActionResult> MarkAsReadOld([FromBody] GenericArgument arg)
        {
            if (arg == null || string.IsNullOrEmpty(arg.argument))
                return BadRequest("Notification ID is required.");

            if (!int.TryParse(arg.argument, out int id))
                return BadRequest("Invalid Notification ID format.");

            var result = await _notificationService.MarkAsReadAsync(id);
            if (!result) return NotFound();
            
            return Ok();
        }
    }
}