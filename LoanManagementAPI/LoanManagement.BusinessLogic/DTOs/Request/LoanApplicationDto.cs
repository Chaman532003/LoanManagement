using System.ComponentModel.DataAnnotations;

namespace LoanManagement.BusinessLogic.DTOs.Request
{
    public class LoanApplicationDto
    {
        [Required, Range(1, int.MaxValue, ErrorMessage = "Invalid loan type")]
        public int LoanTypeId { get; set; }

        [Required, Range(1000, 10000000, ErrorMessage = "Amount must be between ₹1,000 and ₹1 crore")]
        public decimal RequestedAmount { get; set; }

        [Required, Range(1, 360, ErrorMessage = "Tenure must be between 1 and 360 months")]
        public int TenureMonths { get; set; }

        [Required, StringLength(1000)]
        public string Purpose { get; set; } = string.Empty;
    }
}