namespace LoanManagement.BusinessLogic.DTOs.Response
{
    public class LoanApplicationResponseDto
    {
        public int LoanApplicationId { get; set; }
        public string UserName { get; set; } = null!;
        public string LoanTypeName { get; set; } = null!;
        public decimal RequestedAmount { get; set; }
        public int TenureMonths { get; set; }
        public string Status { get; set; } = null!;
        public DateTime AppliedDate { get; set; }
        public string? Remarks { get; set; }
    }
}