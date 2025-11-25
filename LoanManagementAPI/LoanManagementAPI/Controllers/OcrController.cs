using LoanManagement.BusinessLogic.DTOs.Common;
using LoanManagement.BusinessLogic.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LoanManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class OcrController : ControllerBase
    {
        private readonly IOcrService _ocrService;
        private readonly IUserProfileService _userProfileService;
        private readonly ILogger<OcrController> _logger;

        public OcrController(IOcrService ocrService, IUserProfileService userProfileService, ILogger<OcrController> logger)
        {
            _ocrService = ocrService;
            _userProfileService = userProfileService;
            _logger = logger;
        }

        [HttpPost("extract-aadhaar")]
        public async Task<ActionResult<AadhaarDataDto>> ExtractAadhaarData(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("No file uploaded");
            }

            if (!IsValidImageFile(file))
            {
                return BadRequest("Invalid file format. Only JPG, PNG, PDF allowed");
            }

            try
            {
                using var memoryStream = new MemoryStream();
                await file.CopyToAsync(memoryStream);
                var imageData = memoryStream.ToArray();

                var result = await _ocrService.ExtractAadhaarDataAsync(imageData);
                
                _logger.LogInformation("Aadhaar data extracted successfully for file: {FileName}", file.FileName);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error extracting Aadhaar data from file: {FileName}", file.FileName);
                return StatusCode(500, "Error processing Aadhaar document");
            }
        }

        [HttpPost("extract-aadhaar-and-update")]
        public async Task<ActionResult<UserProfileDto>> ExtractAadhaarAndUpdateProfile(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("No file uploaded");
            }

            if (!IsValidImageFile(file))
            {
                return BadRequest("Invalid file format. Only JPG, PNG, PDF allowed");
            }

            try
            {
                var userId = GetCurrentUserId();
                if (userId == 0) return Unauthorized();

                using var memoryStream = new MemoryStream();
                await file.CopyToAsync(memoryStream);
                var imageData = memoryStream.ToArray();

                var aadhaarData = await _ocrService.ExtractAadhaarDataAsync(imageData);
                await _userProfileService.UpdateUserFromAadhaarAsync(userId, aadhaarData);
                
                var updatedProfile = await _userProfileService.GetUserProfileAsync(userId);
                
                _logger.LogInformation("Aadhaar data extracted and profile updated for UserId: {UserId}", userId);
                return Ok(updatedProfile);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error extracting Aadhaar data and updating profile");
                return StatusCode(500, "Error processing Aadhaar document");
            }
        }

        [HttpPost("extract-pan")]
        public async Task<ActionResult<PanDataDto>> ExtractPanData(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("No file uploaded");
            }

            if (!IsValidImageFile(file))
            {
                return BadRequest("Invalid file format. Only JPG, PNG, PDF allowed");
            }

            try
            {
                using var memoryStream = new MemoryStream();
                await file.CopyToAsync(memoryStream);
                var imageData = memoryStream.ToArray();

                var result = await _ocrService.ExtractPanDataAsync(imageData);
                
                _logger.LogInformation("PAN data extracted successfully for file: {FileName}", file.FileName);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error extracting PAN data from file: {FileName}", file.FileName);
                return StatusCode(500, "Error processing PAN document");
            }
        }

        [HttpPost("extract-pan-and-update")]
        public async Task<ActionResult<UserProfileDto>> ExtractPanAndUpdateProfile(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("No file uploaded");
            }

            if (!IsValidImageFile(file))
            {
                return BadRequest("Invalid file format. Only JPG, PNG, PDF allowed");
            }

            try
            {
                var userId = GetCurrentUserId();
                if (userId == 0) return Unauthorized();

                using var memoryStream = new MemoryStream();
                await file.CopyToAsync(memoryStream);
                var imageData = memoryStream.ToArray();

                var panData = await _ocrService.ExtractPanDataAsync(imageData);
                await _userProfileService.UpdateUserFromPanAsync(userId, panData);
                
                var updatedProfile = await _userProfileService.GetUserProfileAsync(userId);
                
                _logger.LogInformation("PAN data extracted and profile updated for UserId: {UserId}", userId);
                return Ok(updatedProfile);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error extracting PAN data and updating profile");
                return StatusCode(500, "Error processing PAN document");
            }
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(userIdClaim, out var userId) ? userId : 0;
        }

        private static bool IsValidImageFile(IFormFile file)
        {
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".pdf" };
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            return allowedExtensions.Contains(extension);
        }
    }
}