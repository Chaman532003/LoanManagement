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
    public class LoanApplication
    {
        [Key]
        public int LoanApplicationId { get; set; }

        [ForeignKey("User")]
        public int UserId { get; set; }
        public User? User { get; set; }

        [ForeignKey("LoanType")]
        public int LoanTypeId { get; set; }
        public LoanType? LoanType { get; set; }

        [ForeignKey("BankAccount")]
        public int? BankAccountId { get; set; }
        public BankAccount? BankAccount { get; set; }

        [Required, Range(1000, 10000000)]
        public decimal RequestedAmount { get; set; }

        [Required, Range(1, 360)]
        public int TenureMonths { get; set; }

        public ApplicationStatus Status { get; set; } = ApplicationStatus.Pending;

        [Required]
        public DateTime AppliedDate { get; set; } = DateTime.Now;
        
        [MaxLength(500)]
        public string? Remarks { get; set; }

        // Navigation properties
        public ICollection<Document> Documents { get; set; } = new List<Document>();
    }
}
