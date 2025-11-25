using System.ComponentModel.DataAnnotations;
using LoanManagement.DataAccess.Models.Enums;

namespace LoanManagement.BusinessLogic.DTOs.Request
{
    public class BankAccountRequestDto
    {
        [Required, StringLength(20)]
        public string AccountNumber { get; set; } = string.Empty;

        [Required, StringLength(11), RegularExpression(@"^[A-Z]{4}0[A-Z0-9]{6}$")]
        public string IFSCCode { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string BankName { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string AccountHolderName { get; set; } = string.Empty;

        public AccountType AccountType { get; set; }
    }
}