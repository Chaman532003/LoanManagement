using LoanManagement.DataAccess.Models.Enums;

namespace LoanManagement.BusinessLogic.DTOs.Response
{
    public class BankAccountResponseDto
    {
        public int Id { get; set; }
        public string AccountNumber { get; set; } = string.Empty;
        public string IFSCCode { get; set; } = string.Empty;
        public string BankName { get; set; } = string.Empty;
        public string AccountHolderName { get; set; } = string.Empty;
        public AccountType AccountType { get; set; }
        public VerificationStatus VerificationStatus { get; set; }
        public bool IsPrimary { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}