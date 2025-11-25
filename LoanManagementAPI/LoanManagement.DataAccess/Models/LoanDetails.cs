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
    public class LoanDetails
    {
        [Key]
        public int LoanId { get; set; }

        [ForeignKey("LoanApplication")]
        public int LoanApplicationId { get; set; }
        public LoanApplication? LoanApplication { get; set; }

        [Required, Range(1000, 10000000)]
        public decimal SanctionedAmount { get; set; }

        [Required, Range(0.01, 50.00)]
        public decimal InterestRate { get; set; }

        [Required, Range(1, 360)]
        public int TotalEMIs { get; set; }

        [Required]
        public DateTime StartDate { get; set; }
        
        [Required]
        public DateTime EndDate { get; set; }

        public LoanStatus LoanStatus { get; set; } = LoanStatus.Active;

        public bool IsFullyPaid { get; set; } = false;

        // Navigation properties
        public ICollection<EMISchedule> EMISchedules { get; set; } = new List<EMISchedule>();
        public ICollection<LoanPayment> LoanPayments { get; set; } = new List<LoanPayment>();
    }
}
