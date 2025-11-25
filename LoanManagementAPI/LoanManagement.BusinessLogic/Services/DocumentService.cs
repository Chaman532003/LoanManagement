using LoanManagement.BusinessLogic.Interfaces;
using LoanManagement.DataAccess.Interfaces;
using LoanManagement.DataAccess.Models;
using LoanManagement.BusinessLogic.DTOs.Request;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Http;

namespace LoanManagement.BusinessLogic.Services
{
    public class DocumentService : IDocumentService
    {
        private readonly IDocumentRepository _documentRepository;
        private readonly ILogger<DocumentService> _logger;
        private readonly INotificationService _notificationService;
        private readonly ILoanApplicationRepository _loanApplicationRepository;

        public DocumentService(IDocumentRepository documentRepository, ILogger<DocumentService> logger, INotificationService notificationService, ILoanApplicationRepository loanApplicationRepository)
        {
            _documentRepository = documentRepository;
            _logger = logger;
            _notificationService = notificationService;
            _loanApplicationRepository = loanApplicationRepository;
        }

        public async Task<Document> UploadDocumentAsync(DocumentUploadDto documentDto, string filePath)
        {
            var document = new Document
            {
                LoanApplicationId = documentDto.LoanApplicationId,
                DocumentType = documentDto.DocumentType,
                FilePath = filePath,
                VerificationStatus = DataAccess.Models.Enums.VerificationStatus.Pending,
                UploadedAt = DateTime.Now
            };
            return await _documentRepository.AddAsync(document);
        }

        public async Task<Document> UploadDocumentAsync(int loanApplicationId, string documentType, string filePath)
        {
            var document = new Document
            {
                LoanApplicationId = loanApplicationId,
                DocumentType = (DataAccess.Models.Enums.DocumentType)Enum.Parse(typeof(DataAccess.Models.Enums.DocumentType), documentType),
                FilePath = filePath,
                VerificationStatus = DataAccess.Models.Enums.VerificationStatus.Pending,
                UploadedAt = DateTime.Now
            };
            return await _documentRepository.AddAsync(document);
        }

        public async Task<bool> VerifyDocumentAsync(int documentId, string status)
        {
            var document = await _documentRepository.GetByIdAsync(documentId);
            if (document == null) return false;

            document.VerificationStatus = (DataAccess.Models.Enums.VerificationStatus)Enum.Parse(typeof(DataAccess.Models.Enums.VerificationStatus), status);
            await _documentRepository.UpdateAsync(document);
            
            // Send notification
            if (document.LoanApplicationId.HasValue)
            {
                var application = await _loanApplicationRepository.GetByIdAsync(document.LoanApplicationId.Value);
                if (application != null)
                {
                    var message = $"Your {document.DocumentType} document has been {status.ToLower()}";
                    await _notificationService.SendNotificationAsync(application.UserId, message);
                }
            }
            
            return true;
        }

        public async Task<IEnumerable<Document>> GetApplicationDocumentsAsync(int loanApplicationId)
        {
            return await _documentRepository.GetByLoanApplicationIdAsync(loanApplicationId);
        }

        public async Task<IEnumerable<Document>> GetPendingDocumentsAsync()
        {
            return await _documentRepository.GetByVerificationStatusAsync(DataAccess.Models.Enums.VerificationStatus.Pending);
        }

        public async Task<Document?> GetDocumentByIdAsync(int documentId)
        {
            return await _documentRepository.GetByIdAsync(documentId);
        }

        public async Task<bool> DeleteDocumentAsync(int documentId)
        {
            await _documentRepository.DeleteAsync(documentId);
            return true;
        }
    }
}