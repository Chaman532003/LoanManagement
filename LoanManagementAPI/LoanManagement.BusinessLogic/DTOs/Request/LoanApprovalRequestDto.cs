using System.ComponentModel.DataAnnotations;

namespace LoanManagement.BusinessLogic.DTOs.Request
{
    public class LoanApprovalRequestDto
    {
        public int LoanApplicationId { get; set; }

        [Range(1000, 10000000)]
        public decimal SanctionedAmount { get; set; }

        [Range(1, 50)]
        public decimal InterestRate { get; set; }

        [Range(1, 360)]
        public int TenureMonths { get; set; }

        [MaxLength(500)]
        public string? Remarks { get; set; }
    }

    public class LoanRejectionRequestDto
    {
        public int LoanApplicationId { get; set; }

        [Required, MaxLength(500)]
        public string Remarks { get; set; } = string.Empty;
    }
}