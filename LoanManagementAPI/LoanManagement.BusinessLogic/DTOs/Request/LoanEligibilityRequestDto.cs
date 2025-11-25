using System.ComponentModel.DataAnnotations;

namespace LoanManagement.BusinessLogic.DTOs.Request
{
    public class LoanEligibilityRequestDto
    {
        [Range(1000, 10000000)]
        public decimal RequestedAmount { get; set; }

        [Range(1, 360)]
        public int TenureMonths { get; set; }

        public int LoanTypeId { get; set; }
    }

    public class EMICalculatorRequestDto
    {
        [Range(1000, 10000000)]
        public decimal LoanAmount { get; set; }

        [Range(1, 50)]
        public decimal InterestRate { get; set; }

        [Range(1, 360)]
        public int TenureMonths { get; set; }
    }
}