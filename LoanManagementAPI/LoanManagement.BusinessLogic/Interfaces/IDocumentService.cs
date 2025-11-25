using LoanManagement.DataAccess.Models;
using LoanManagement.BusinessLogic.DTOs.Request;

namespace LoanManagement.BusinessLogic.Interfaces
{
    public interface IDocumentService
    {
        Task<Document> UploadDocumentAsync(DocumentUploadDto documentDto, string filePath);
        Task<Document> UploadDocumentAsync(int loanApplicationId, string documentType, string filePath);
        Task<bool> VerifyDocumentAsync(int documentId, string status);
        Task<IEnumerable<Document>> GetApplicationDocumentsAsync(int loanApplicationId);
        Task<IEnumerable<Document>> GetPendingDocumentsAsync();
        Task<Document?> GetDocumentByIdAsync(int documentId);
        Task<bool> DeleteDocumentAsync(int documentId);
    }
}