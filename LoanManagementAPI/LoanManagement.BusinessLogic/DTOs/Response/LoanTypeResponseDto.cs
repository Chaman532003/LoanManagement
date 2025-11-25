namespace LoanManagement.BusinessLogic.DTOs.Response
{
    public class LoanTypeResponseDto
    {
        public int LoanTypeId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal InterestRate { get; set; }
        public int MinTenure { get; set; }
        public int MaxTenure { get; set; }
        public decimal MinAmount { get; set; }
        public decimal MaxAmount { get; set; }
        public bool IsActive { get; set; }
    }
}