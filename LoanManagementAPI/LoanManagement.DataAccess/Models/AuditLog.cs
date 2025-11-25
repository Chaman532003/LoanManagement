using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanManagement.DataAccess.Models
{
    public class AuditLog
    {
        [Key]
        public int LogId { get; set; }

        [Required, MaxLength(50)]
        public string ActionType { get; set; } = null!; // LoanApproved, PaymentUpdated, etc.

        [ForeignKey("User")]
        public int PerformedBy { get; set; }
        public User? User { get; set; }

        [MaxLength(200)]
        public string Description { get; set; } = null!;

        public DateTime ActionDate { get; set; } = DateTime.Now;
    }
}
