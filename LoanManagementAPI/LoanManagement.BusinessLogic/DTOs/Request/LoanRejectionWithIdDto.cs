using System.ComponentModel.DataAnnotations;

namespace LoanManagement.BusinessLogic.DTOs.Request
{
    public class LoanRejectionWithIdDto
    {
        [Required, Range(1, int.MaxValue)]
        public int LoanApplicationId { get; set; }

        [Required, StringLength(500)]
        public string Remarks { get; set; } = string.Empty;
    }
}