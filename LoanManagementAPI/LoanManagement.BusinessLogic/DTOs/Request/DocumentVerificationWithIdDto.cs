using System.ComponentModel.DataAnnotations;

namespace LoanManagement.BusinessLogic.DTOs.Request
{
    public class DocumentVerificationWithIdDto
    {
        [Required, Range(1, int.MaxValue)]
        public int DocumentId { get; set; }

        [Required]
        public string Status { get; set; } = string.Empty;
    }
}