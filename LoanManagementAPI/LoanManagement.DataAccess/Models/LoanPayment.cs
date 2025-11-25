using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LoanManagement.DataAccess.Models.Enums;

namespace LoanManagement.DataAccess.Models
{
    public class LoanPayment
    {
        public int LoanPaymentId { get; set; }

        [ForeignKey("EMISchedule")]
        public int EMIId { get; set; }
        public EMISchedule? EMISchedule { get; set; }

        [ForeignKey("LoanDetails")]
        public int LoanId { get; set; }
        public LoanDetails? LoanDetails { get; set; }

        [Required, Range(0.01, double.MaxValue)]
        public decimal AmountPaid { get; set; }

        [Required]
        public DateTime PaymentDate { get; set; } = DateTime.Now;

        public PaymentMode PaymentMode { get; set; }

        public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Paid;

        [Required, MaxLength(100), RegularExpression(@"^[A-Za-z0-9_-]+$", ErrorMessage = "Invalid transaction reference format")]
        public string TransactionReference { get; set; } = null!;

        [ForeignKey("BankAccount")]
        public int? BankAccountId { get; set; }
        public BankAccount? BankAccount { get; set; } 
    }
}
