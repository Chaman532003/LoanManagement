using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using LoanManagement.DataAccess.Interfaces;
using LoanManagement.DataAccess.Models;
using System.Security.Claims;

namespace LoanManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    public class UserPreferenceController : ControllerBase
    {
        private readonly IUserPreferenceRepository _preferenceRepository;
        private readonly ILogger<UserPreferenceController> _logger;

        public UserPreferenceController(IUserPreferenceRepository preferenceRepository, ILogger<UserPreferenceController> logger)
        {
            _preferenceRepository = preferenceRepository;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var preferences = await _preferenceRepository.GetAllByUserIdAsync(userId);
            
            var result = preferences.ToDictionary(p => p.Key, p => p.Value);
            return Ok(result);
        }

        [HttpGet("{key}")]
        public async Task<IActionResult> Get(string key)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var preference = await _preferenceRepository.GetByUserIdAndKeyAsync(userId, key);
            
            if (preference == null)
                return NotFound(new { message = "Preference not found" });
            
            return Ok(new { key = preference.Key, value = preference.Value });
        }

        [HttpPost]
        public async Task<IActionResult> Upsert([FromBody] PreferenceRequest request)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            
            await _preferenceRepository.UpsertAsync(userId, request.Key, request.Value);
            _logger.LogInformation("Preference updated: {Key} = {Value} for user {UserId}", request.Key, request.Value, userId);
            
            return Ok(new { message = "Preference saved successfully" });
        }

        [HttpPost("bulk")]
        public async Task<IActionResult> UpsertBulk([FromBody] Dictionary<string, string> preferences)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            
            foreach (var pref in preferences)
            {
                await _preferenceRepository.UpsertAsync(userId, pref.Key, pref.Value);
            }
            
            _logger.LogInformation("Bulk preferences updated for user {UserId}", userId);
            return Ok(new { message = "Preferences saved successfully" });
        }
    }

    public class PreferenceRequest
    {
        public string Key { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
    }
}
