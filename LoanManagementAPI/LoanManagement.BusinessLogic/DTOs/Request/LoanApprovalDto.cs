using System.ComponentModel.DataAnnotations;

namespace LoanManagement.BusinessLogic.DTOs.Request
{
    public class LoanApprovalDto
    {
        [Required, Range(1, int.MaxValue, ErrorMessage = "Invalid loan application ID")]
        public int LoanApplicationId { get; set; }

        [Required, Range(1000, 10000000, ErrorMessage = "Sanctioned amount must be between ₹1,000 and ₹1 crore")]
        public decimal SanctionedAmount { get; set; }

        [Required, Range(0.01, 50.00, ErrorMessage = "Interest rate must be between 0.01% and 50%")]
        public decimal InterestRate { get; set; }

        [Required, Range(1, 360, ErrorMessage = "Total EMIs must be between 1 and 360")]
        public int TotalEMIs { get; set; }
    }
}