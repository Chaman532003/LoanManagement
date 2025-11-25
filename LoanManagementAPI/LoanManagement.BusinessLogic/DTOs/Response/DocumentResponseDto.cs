using LoanManagement.DataAccess.Models.Enums;

namespace LoanManagement.BusinessLogic.DTOs.Response
{
    public class DocumentResponseDto
    {
        public int DocumentId { get; set; }
        public int LoanApplicationId { get; set; }
        public DocumentType DocumentType { get; set; }
        public string FilePath { get; set; } = string.Empty;
        public VerificationStatus VerificationStatus { get; set; }
        public DateTime UploadedAt { get; set; }
    }
}