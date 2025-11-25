using System.ComponentModel.DataAnnotations;
using LoanManagement.DataAccess.Models.Enums;

namespace LoanManagement.BusinessLogic.DTOs.Request
{
    public class PaymentDto
    {
        [Required, Range(1, int.MaxValue, ErrorMessage = "Invalid EMI ID")]
        public int EMIId { get; set; }

        [Required, Range(0.01, 10000000, ErrorMessage = "Invalid payment amount")]
        public decimal Amount { get; set; }

        [Required]
        public PaymentMode PaymentMode { get; set; }

        [Required, MaxLength(100), RegularExpression(@"^[A-Za-z0-9_-]+$", ErrorMessage = "Invalid transaction reference format")]
        public string TransactionReference { get; set; } = null!;
    }
}