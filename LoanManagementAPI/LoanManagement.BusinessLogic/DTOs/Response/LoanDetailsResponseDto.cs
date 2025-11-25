namespace LoanManagement.BusinessLogic.DTOs.Response
{
    public class LoanDetailsResponseDto
    {
        public int LoanId { get; set; }
        public int LoanApplicationId { get; set; }
        public decimal SanctionedAmount { get; set; }
        public decimal InterestRate { get; set; }
        public int TotalEMIs { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string LoanStatus { get; set; } = null!;
        public bool IsFullyPaid { get; set; }
        public decimal OutstandingAmount { get; set; }
    }
}