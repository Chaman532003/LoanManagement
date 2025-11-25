using System.ComponentModel.DataAnnotations;

namespace LoanManagement.BusinessLogic.DTOs.Request
{
    public class LoanApplicationRequestDto
    {
        public int UserId { get; set; }

        [Required, Range(1, int.MaxValue)]
        public int LoanTypeId { get; set; }

        [Required, Range(1000, 10000000)]
        public decimal RequestedAmount { get; set; }

        [Required, Range(6, 360)]
        public int TenureMonths { get; set; }

        [Required, StringLength(1000)]
        public string Purpose { get; set; } = string.Empty;
    }
}