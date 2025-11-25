namespace LoanManagement.BusinessLogic.DTOs.Response
{
    public class LoanEligibilityResponseDto
    {
        public bool IsEligible { get; set; }
        public decimal MaxEligibleAmount { get; set; }
        public decimal RequestedAmount { get; set; }
        public int CreditScore { get; set; }
        public decimal MonthlyEMI { get; set; }
        public string[] Reasons { get; set; } = Array.Empty<string>();
        public string Message { get; set; } = string.Empty;
    }
}