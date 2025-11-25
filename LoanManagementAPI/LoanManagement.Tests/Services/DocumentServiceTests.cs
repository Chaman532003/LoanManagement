using LoanManagement.BusinessLogic.DTOs.Request;
using LoanManagement.BusinessLogic.Interfaces;
using LoanManagement.BusinessLogic.Services;
using LoanManagement.DataAccess.Interfaces;
using LoanManagement.DataAccess.Models;
using LoanManagement.DataAccess.Models.Enums;
using Microsoft.Extensions.Logging;
using Moq;

namespace LoanManagement.Tests.Services
{
    public class DocumentServiceTests
    {
        private readonly Mock<IDocumentRepository> _mockDocumentRepository;
        private readonly Mock<ILogger<DocumentService>> _mockLogger;
        private readonly Mock<INotificationService> _mockNotificationService;
        private readonly Mock<ILoanApplicationRepository> _mockLoanApplicationRepository;
        private readonly DocumentService _documentService;

        public DocumentServiceTests()
        {
            _mockDocumentRepository = new Mock<IDocumentRepository>();
            _mockLogger = new Mock<ILogger<DocumentService>>();
            _mockNotificationService = new Mock<INotificationService>();
            _mockLoanApplicationRepository = new Mock<ILoanApplicationRepository>();
            
            _documentService = new DocumentService(
                _mockDocumentRepository.Object,
                _mockLogger.Object,
                _mockNotificationService.Object,
                _mockLoanApplicationRepository.Object);
        }

        [Fact]
        public async Task UploadDocumentAsync_WithDocumentDto_ShouldReturnDocument()
        {
            var documentDto = new DocumentUploadDto 
            { 
                LoanApplicationId = 1, 
                DocumentType = DocumentType.PAN 
            };
            var filePath = "/uploads/document.pdf";
            var document = new Document { DocumentId = 1, LoanApplicationId = 1 };
            
            _mockDocumentRepository.Setup(r => r.AddAsync(It.IsAny<Document>())).ReturnsAsync(document);

            var result = await _documentService.UploadDocumentAsync(documentDto, filePath);

            Assert.NotNull(result);
            Assert.Equal(document.DocumentId, result.DocumentId);
            _mockDocumentRepository.Verify(r => r.AddAsync(It.IsAny<Document>()), Times.Once);
        }

        [Fact]
        public async Task UploadDocumentAsync_WithParameters_ShouldReturnDocument()
        {
            var loanApplicationId = 1;
            var documentType = "PAN";
            var filePath = "/uploads/document.pdf";
            var document = new Document { DocumentId = 1, LoanApplicationId = loanApplicationId };
            
            _mockDocumentRepository.Setup(r => r.AddAsync(It.IsAny<Document>())).ReturnsAsync(document);

            var result = await _documentService.UploadDocumentAsync(loanApplicationId, documentType, filePath);

            Assert.NotNull(result);
            Assert.Equal(loanApplicationId, result.LoanApplicationId);
            _mockDocumentRepository.Verify(r => r.AddAsync(It.IsAny<Document>()), Times.Once);
        }

        [Fact]
        public async Task VerifyDocumentAsync_WithValidDocument_ShouldReturnTrue()
        {
            var documentId = 1;
            var status = "Verified";
            var document = new Document 
            { 
                DocumentId = documentId, 
                LoanApplicationId = 1,
                VerificationStatus = VerificationStatus.Pending 
            };
            var application = new LoanApplication { LoanApplicationId = 1, UserId = 1 };
            
            _mockDocumentRepository.Setup(r => r.GetByIdAsync(documentId)).ReturnsAsync(document);
            _mockDocumentRepository.Setup(r => r.UpdateAsync(It.IsAny<Document>())).Returns(Task.CompletedTask);
            _mockLoanApplicationRepository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(application);
            _mockNotificationService.Setup(n => n.SendNotificationAsync(It.IsAny<int>(), It.IsAny<string>())).Returns(Task.CompletedTask);

            var result = await _documentService.VerifyDocumentAsync(documentId, status);

            Assert.True(result);
            _mockDocumentRepository.Verify(r => r.UpdateAsync(document), Times.Once);
            _mockNotificationService.Verify(n => n.SendNotificationAsync(1, It.IsAny<string>()), Times.Once);
        }

        [Fact]
        public async Task VerifyDocumentAsync_WithInvalidDocument_ShouldReturnFalse()
        {
            var documentId = 999;
            var status = "Approved";
            
            _mockDocumentRepository.Setup(r => r.GetByIdAsync(documentId)).ReturnsAsync((Document?)null);

            var result = await _documentService.VerifyDocumentAsync(documentId, status);

            Assert.False(result);
            _mockDocumentRepository.Verify(r => r.UpdateAsync(It.IsAny<Document>()), Times.Never);
        }

        [Fact]
        public async Task GetApplicationDocumentsAsync_WithValidApplicationId_ShouldReturnDocuments()
        {
            var loanApplicationId = 1;
            var documents = new List<Document>
            {
                new Document { DocumentId = 1, LoanApplicationId = loanApplicationId },
                new Document { DocumentId = 2, LoanApplicationId = loanApplicationId }
            };
            
            _mockDocumentRepository.Setup(r => r.GetByLoanApplicationIdAsync(loanApplicationId)).ReturnsAsync(documents);

            var result = await _documentService.GetApplicationDocumentsAsync(loanApplicationId);

            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
            _mockDocumentRepository.Verify(r => r.GetByLoanApplicationIdAsync(loanApplicationId), Times.Once);
        }

        [Fact]
        public async Task GetPendingDocumentsAsync_ShouldReturnPendingDocuments()
        {
            var pendingDocuments = new List<Document>
            {
                new Document { DocumentId = 1, VerificationStatus = VerificationStatus.Pending },
                new Document { DocumentId = 2, VerificationStatus = VerificationStatus.Pending }
            };
            
            _mockDocumentRepository.Setup(r => r.GetByVerificationStatusAsync(VerificationStatus.Pending)).ReturnsAsync(pendingDocuments);

            var result = await _documentService.GetPendingDocumentsAsync();

            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
            _mockDocumentRepository.Verify(r => r.GetByVerificationStatusAsync(VerificationStatus.Pending), Times.Once);
        }

        [Fact]
        public async Task DeleteDocumentAsync_ShouldReturnTrue()
        {
            var documentId = 1;
            
            _mockDocumentRepository.Setup(r => r.DeleteAsync(documentId)).Returns(Task.CompletedTask);

            var result = await _documentService.DeleteDocumentAsync(documentId);

            Assert.True(result);
            _mockDocumentRepository.Verify(r => r.DeleteAsync(documentId), Times.Once);
        }
    }
}