using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using LoanManagement.BusinessLogic.Interfaces;
using LoanManagement.BusinessLogic.DTOs.Request;
using LoanManagement.BusinessLogic.DTOs.Response;
using LoanManagement.BusinessLogic.DTOs.Common;
using AutoMapper;
using System.Security.Claims;

namespace LoanManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    public class DocumentController : BaseController
    {
        private readonly IDocumentService _documentService;
        private readonly ILogger<DocumentController> _logger;

        public DocumentController(IDocumentService documentService, IMapper mapper, ILogger<DocumentController> logger) : base(mapper)
        {
            _documentService = documentService;
            _logger = logger;
        }

        [HttpPost("upload")]
        [Authorize(Roles = "Customer")]
        public async Task<ActionResult<DocumentResponseDto>> Upload([FromForm] DocumentUploadRequestDto uploadDto)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            _logger.LogInformation("Document upload for loan: {LoanId} by user: {UserId}", uploadDto.LoanApplicationId, userId);
            
            var filePath = await SaveFileAsync(uploadDto.File);
            var document = await _documentService.UploadDocumentAsync(_mapper.Map<DocumentUploadDto>(uploadDto), filePath);
            var response = _mapper.Map<DocumentResponseDto>(document);
            
            _logger.LogInformation("Document uploaded successfully: {DocumentId}", document.DocumentId);
            return Ok(response);
        }

        [HttpPost("verify")]
        [Authorize(Roles = "Admin,LoanOfficer")]
        public async Task<IActionResult> Verify([FromBody] DocumentVerificationWithIdDto verificationDto)
        {
            try
            {
                _logger.LogInformation("Verifying document: {DocumentId} with status: {Status}", verificationDto.DocumentId, verificationDto.Status);
                
                var result = await _documentService.VerifyDocumentAsync(verificationDto.DocumentId, verificationDto.Status);
                if (!result)
                {
                    _logger.LogWarning("Document not found for verification: {DocumentId}", verificationDto.DocumentId);
                    return NotFound(new { message = "Document not found" });
                }
                
                _logger.LogInformation("Document verified successfully: {DocumentId}", verificationDto.DocumentId);
                return Ok(new { message = $"Document {verificationDto.Status.ToLower()} successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error verifying document: {DocumentId}", verificationDto.DocumentId);
                return StatusCode(500, new { message = "Internal server error" });
            }
        }

        [HttpGet("{loanId}")]
        [Authorize(Roles = "Admin,LoanOfficer,Customer")]
        public async Task<ActionResult<IEnumerable<DocumentResponseDto>>> GetByLoan(int loanId)
        {
            _logger.LogInformation("Getting documents for loan: {LoanId}", loanId);
            var documents = await _documentService.GetApplicationDocumentsAsync(loanId);
            var response = _mapper.Map<IEnumerable<DocumentResponseDto>>(documents);
            return Ok(response);
        }

        [HttpGet("document")]
        [Authorize(Roles = "Admin,LoanOfficer,Customer")]
        public async Task<ActionResult<IEnumerable<DocumentResponseDto>>> GetByApplication([FromQuery] int applicationId)
        {
            if (applicationId <= 0)
                return BadRequest("Valid Application ID is required.");

            var documents = await _documentService.GetApplicationDocumentsAsync(applicationId);
            var response = _mapper.Map<IEnumerable<DocumentResponseDto>>(documents);
            return Ok(response);
        }

        [HttpGet("pending")]
        [Authorize(Roles = "Admin,LoanOfficer")]
        public async Task<ActionResult<IEnumerable<DocumentResponseDto>>> GetPending()
        {
            var documents = await _documentService.GetPendingDocumentsAsync();
            var response = _mapper.Map<IEnumerable<DocumentResponseDto>>(documents);
            return Ok(response);
        }

        [HttpGet("download/{id}")]
        [Authorize(Roles = "Admin,LoanOfficer,Customer")]
        public async Task<IActionResult> Download(int id)
        {
            try
            {
                _logger.LogInformation("Downloading document with ID: {DocumentId}", id);
                
                var document = await _documentService.GetDocumentByIdAsync(id);
                if (document == null)
                {
                    _logger.LogWarning("Document not found: {DocumentId}", id);
                    return NotFound(new { message = "Document not found" });
                }

                byte[] fileBytes;
                string fileName;
                
                // Check if document is stored as binary data
                if (document.DocumentData != null && document.DocumentData.Length > 0)
                {
                    fileBytes = document.DocumentData;
                    fileName = $"{document.DocumentType}_{document.DocumentId}.pdf";
                    _logger.LogInformation("Using binary data for document: {DocumentId}", id);
                }
                // Otherwise, try to read from file path
                else if (!string.IsNullOrEmpty(document.FilePath))
                {
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), document.FilePath.TrimStart('/'));
                    if (!System.IO.File.Exists(filePath))
                    {
                        _logger.LogWarning("File not found on disk: {FilePath}", filePath);
                        return NotFound(new { message = "File not found on disk" });
                    }
                    
                    fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);
                    fileName = Path.GetFileName(document.FilePath);
                    _logger.LogInformation("Using file path for document: {DocumentId}, Path: {FilePath}", id, filePath);
                }
                else
                {
                    _logger.LogWarning("No file data or path found for document: {DocumentId}", id);
                    return NotFound(new { message = "No file data available" });
                }

                var contentType = GetContentType(fileName);
                
                _logger.LogInformation("Document downloaded successfully: {DocumentId}, File: {FileName}, Size: {Size} bytes", id, fileName, fileBytes.Length);
                return File(fileBytes, contentType, fileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error downloading document: {DocumentId}", id);
                return StatusCode(500, new { message = "Internal server error" });
            }
        }

        private string GetContentType(string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
                return "application/octet-stream";

            var extension = Path.GetExtension(fileName).ToLowerInvariant();
            
            return extension switch
            {
                ".pdf" => "application/pdf",
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                ".doc" => "application/msword",
                ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                _ => "application/octet-stream"
            };
        }

        [HttpDelete("delete")]
        [Authorize(Roles = "Admin,LoanOfficer")]
        public async Task<IActionResult> Delete([FromQuery] GenericArgument arg)
        {
            if (arg == null || string.IsNullOrEmpty(arg.argument))
                return BadRequest("Document ID is required.");

            if (!int.TryParse(arg.argument, out int id))
                return BadRequest("Invalid Document ID format.");

            var result = await _documentService.DeleteDocumentAsync(id);
            if (!result) return NotFound();
            
            return NoContent();
        }

        private async Task<string> SaveFileAsync(IFormFile file)
        {
            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "uploads");
            Directory.CreateDirectory(uploadsFolder);
            
            var fileName = $"{Guid.NewGuid()}_{file.FileName}";
            var filePath = Path.Combine(uploadsFolder, fileName);
            
            using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);
            
            return filePath;
        }
    }
}