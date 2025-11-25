using LoanManagement.BusinessLogic.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LoanManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestOcrController : ControllerBase
    {
        private readonly IOcrService _ocrService;
        private readonly ILogger<TestOcrController> _logger;

        public TestOcrController(IOcrService ocrService, ILogger<TestOcrController> logger)
        {
            _ocrService = ocrService;
            _logger = logger;
        }

        [HttpPost("test-aadhaar")]
        public async Task<IActionResult> TestAadhaar(IFormFile file)
        {
            if (file == null) return BadRequest("No file uploaded");

            try
            {
                using var memoryStream = new MemoryStream();
                await file.CopyToAsync(memoryStream);
                var imageData = memoryStream.ToArray();

                var result = await _ocrService.ExtractAadhaarDataAsync(imageData);
                
                return Ok(new
                {
                    success = true,
                    extractedData = result,
                    fileName = file.FileName,
                    fileSize = file.Length
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "OCR test failed");
                return Ok(new
                {
                    success = false,
                    error = ex.Message,
                    fileName = file.FileName
                });
            }
        }

        [HttpPost("test-pan")]
        public async Task<IActionResult> TestPan(IFormFile file)
        {
            if (file == null) return BadRequest("No file uploaded");

            try
            {
                using var memoryStream = new MemoryStream();
                await file.CopyToAsync(memoryStream);
                var imageData = memoryStream.ToArray();

                var result = await _ocrService.ExtractPanDataAsync(imageData);
                
                return Ok(new
                {
                    success = true,
                    extractedData = result,
                    fileName = file.FileName,
                    fileSize = file.Length
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "OCR test failed");
                return Ok(new
                {
                    success = false,
                    error = ex.Message,
                    fileName = file.FileName
                });
            }
        }
    }
}