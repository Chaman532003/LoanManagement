using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using LoanManagement.DataAccess.Interfaces;
using LoanManagement.DataAccess.Models;
using LoanManagement.DataAccess.Models.Enums;

namespace LoanManagementAPI.Controllers
{
    [Route("api/user")]
    [Authorize]
    public class KycController : ControllerBase
    {
        private readonly IDocumentRepository _documentRepository;
        private readonly IUserRepository _userRepository;

        public KycController(IDocumentRepository documentRepository, IUserRepository userRepository)
        {
            _documentRepository = documentRepository;
            _userRepository = userRepository;
        }

        [HttpGet("kyc-status")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> GetKycStatus()
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                
                var documents = await _documentRepository.GetByUserIdAsync(userId);
                var aadhaar = documents.FirstOrDefault(d => d.DocumentType == DocumentType.AadharCard);
                var pan = documents.FirstOrDefault(d => d.DocumentType == DocumentType.PAN);
                
                bool hasDocuments = aadhaar != null && pan != null;
                string status = "NotUploaded";
                
                if (hasDocuments)
                {
                    if (aadhaar!.VerificationStatus == VerificationStatus.Verified && 
                        pan!.VerificationStatus == VerificationStatus.Verified)
                    {
                        status = "Verified";
                    }
                    else if (aadhaar.VerificationStatus == VerificationStatus.Rejected || 
                             pan.VerificationStatus == VerificationStatus.Rejected)
                    {
                        status = "Rejected";
                    }
                    else
                    {
                        status = "Pending";
                    }
                }
                
                return Ok(new { hasDocuments, status });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpPost("upload-kyc")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> UploadKyc()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var form = await Request.ReadFormAsync();
            
            var aadhaarFile = form.Files.GetFile("aadhaarDocument");
            var panFile = form.Files.GetFile("panDocument");
            
            if (aadhaarFile == null || panFile == null)
            {
                return BadRequest(new { message = "Both Aadhaar and PAN documents are required" });
            }

            // Get next loan officer using round-robin
            var assignedOfficerId = await GetNextLoanOfficerAsync();

            // Save Aadhaar in DocumentData
            using (var ms = new MemoryStream())
            {
                await aadhaarFile.CopyToAsync(ms);
                var aadhaarDoc = new Document
                {
                    UserId = userId,
                    DocumentType = DocumentType.AadharCard,
                    DocumentData = ms.ToArray(),
                    UploadedAt = DateTime.UtcNow,
                    VerificationStatus = VerificationStatus.Pending,
                    AssignedToOfficerId = assignedOfficerId
                };
                await _documentRepository.AddAsync(aadhaarDoc);
            }

            // Save PAN in FilePath
            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "uploads", "kyc");
            Directory.CreateDirectory(uploadsFolder);
            var panFileName = $"PAN_{userId}_{DateTime.UtcNow.Ticks}{Path.GetExtension(panFile.FileName)}";
            var panFilePath = Path.Combine(uploadsFolder, panFileName);
            
            using (var stream = new FileStream(panFilePath, FileMode.Create))
            {
                await panFile.CopyToAsync(stream);
            }
            
            var panDoc = new Document
            {
                UserId = userId,
                DocumentType = DocumentType.PAN,
                FilePath = panFilePath,
                UploadedAt = DateTime.UtcNow,
                VerificationStatus = VerificationStatus.Pending,
                AssignedToOfficerId = assignedOfficerId
            };
            await _documentRepository.AddAsync(panDoc);

            return Ok(new { message = "KYC documents uploaded successfully" });
        }

        private async Task<int?> GetNextLoanOfficerAsync()
        {
            var loanOfficers = (await _userRepository.GetAllAsync())
                .Where(u => u.Role != null && u.Role.RoleName == LoanManagement.DataAccess.Models.Enums.RoleType.LoanOfficer && u.IsActive)
                .OrderBy(u => u.UserId)
                .ToList();

            if (!loanOfficers.Any()) return null;

            var assignmentCounts = new Dictionary<int, int>();
            foreach (var officer in loanOfficers)
            {
                var count = (await _documentRepository.GetAllAsync())
                    .Count(d => d.AssignedToOfficerId == officer.UserId && d.VerificationStatus == VerificationStatus.Pending);
                assignmentCounts[officer.UserId] = count;
            }

            return assignmentCounts.OrderBy(x => x.Value).ThenBy(x => x.Key).First().Key;
        }

        [HttpGet("pending-kyc")]
        [Authorize(Roles = "LoanOfficer,Admin")]
        public async Task<IActionResult> GetPendingKyc()
        {
            var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
            
            var documents = (await _documentRepository.GetByVerificationStatusAsync(VerificationStatus.Pending)).ToList();
            
            // Filter by assigned officer if user is LoanOfficer
            if (userRole == "LoanOfficer")
            {
                documents = documents.Where(d => d.AssignedToOfficerId == currentUserId).ToList();
            }
            
            var kycDocs = documents.Where(d => d.DocumentType == DocumentType.AadharCard || d.DocumentType == DocumentType.PAN)
                .GroupBy(d => d.UserId)
                .Select(g => {
                    var user = g.First().User;
                    return new
                    {
                        userId = g.Key,
                        userName = user != null ? $"{user.FirstName} {user.LastName}" : "Unknown",
                        email = user?.Email,
                        phone = user?.PhoneNumber,
                        documents = g.Select(d => new { 
                            d.DocumentId, 
                            documentType = d.DocumentType.ToString(), 
                            uploadedAt = d.UploadedAt.ToString("yyyy-MM-dd HH:mm"),
                            d.AssignedToOfficerId 
                        }).ToList()
                    };
                })
                .ToList();
            
            return Ok(kycDocs);
        }

        [HttpPost("verify-kyc")]
        [Authorize(Roles = "LoanOfficer,Admin")]
        public async Task<IActionResult> VerifyKyc([FromBody] VerifyKycRequest request)
        {
            var document = await _documentRepository.GetByIdAsync(request.DocumentId);
            if (document == null) return NotFound();

            document.VerificationStatus = request.Approve ? VerificationStatus.Verified : VerificationStatus.Rejected;
            document.VerifiedAt = DateTime.UtcNow;
            document.Remarks = request.Remarks;
            
            await _documentRepository.UpdateAsync(document);
            
            return Ok(new { message = "Document verification updated" });
        }
    }

    public class VerifyKycRequest
    {
        public int DocumentId { get; set; }
        public bool Approve { get; set; }
        public string? Remarks { get; set; }
    }
}
