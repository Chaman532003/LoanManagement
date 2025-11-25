using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LoanManagement.DataAccess.Models.Enums;

namespace LoanManagement.DataAccess.Models
{
    public class SupportTicket
    {
        [Key]
        public int TicketId { get; set; }

        [ForeignKey("User")]
        public int UserId { get; set; }
        public User? User { get; set; }

        [Required, MaxLength(150)]
        public string Subject { get; set; } = null!;

        [Required]
        public string Message { get; set; } = null!;

        public TicketStatus Status { get; set; } = TicketStatus.Open;

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? ResolvedAt { get; set; }
        
        public string? Response { get; set; }
    }
}
