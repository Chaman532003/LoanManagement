using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
using LoanManagement.DataAccess.Models.Enums;

namespace LoanManagement.BusinessLogic.DTOs.Request
{
    public class DocumentUploadDto
    {
        [Required, Range(1, int.MaxValue, ErrorMessage = "Invalid loan application ID")]
        public int LoanApplicationId { get; set; }

        [Required]
        public DocumentType DocumentType { get; set; }

        [Required]
        public IFormFile File { get; set; } = null!;
    }
}