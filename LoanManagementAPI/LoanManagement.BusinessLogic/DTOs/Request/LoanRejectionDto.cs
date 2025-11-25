using System.ComponentModel.DataAnnotations;

namespace LoanManagement.BusinessLogic.DTOs.Request
{
    public class LoanRejectionDto
    {
        [Required, StringLength(500)]
        public string Remarks { get; set; } = string.Empty;
    }
}