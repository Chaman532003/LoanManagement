using System.ComponentModel.DataAnnotations;
using LoanManagement.DataAccess.Models.Enums;
using Microsoft.AspNetCore.Http;

namespace LoanManagement.BusinessLogic.DTOs.Request
{
    public class DocumentUploadRequestDto
    {
        public int LoanApplicationId { get; set; }

        public DocumentType DocumentType { get; set; }

        [Required]
        public IFormFile File { get; set; } = null!;
    }
}