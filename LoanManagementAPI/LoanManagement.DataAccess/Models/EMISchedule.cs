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
    public class EMISchedule
    {
        [Key]
        public int EMIId { get; set; }

        [ForeignKey("LoanDetails")]
        public int LoanId { get; set; }
        public LoanDetails? LoanDetails { get; set; }

        [Required, Range(1, 360)]
        public int EMI_Number { get; set; }

        [Required, Range(0, double.MaxValue)]
        public decimal PrincipalComponent { get; set; }

        [Required, Range(0, double.MaxValue)]
        public decimal InterestComponent { get; set; }

        [Required]
        public DateTime DueDate { get; set; }

        public EMIStatus Status { get; set; } = EMIStatus.Pending;

        // Navigation properties
        public ICollection<LoanPayment> LoanPayments { get; set; } = new List<LoanPayment>();
    }
}
