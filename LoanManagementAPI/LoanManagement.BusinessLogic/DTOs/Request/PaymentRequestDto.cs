using System.ComponentModel.DataAnnotations;
using LoanManagement.DataAccess.Models.Enums;

namespace LoanManagement.BusinessLogic.DTOs.Request
{
    public class PaymentRequestDto
    {
        [Required]
        public int LoanId { get; set; }

        public int? EMIId { get; set; }

        [Required, Range(1, double.MaxValue)]
        public decimal Amount { get; set; }

        [Required]
        public PaymentMode PaymentMode { get; set; }

        [StringLength(100)]
        public string? TransactionReference { get; set; }
    }
}