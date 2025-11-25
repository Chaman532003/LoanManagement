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
    public class Document
    {
        [Key]
        public int DocumentId { get; set; }

        [ForeignKey("User")]
        public int? UserId { get; set; }
        public User? User { get; set; }

        [ForeignKey("LoanApplication")]
        public int? LoanApplicationId { get; set; }
        public LoanApplication? LoanApplication { get; set; }

        public DocumentType DocumentType { get; set; }

        [MaxLength(500)]
        public string? FilePath { get; set; }

        public byte[]? DocumentData { get; set; }

        public VerificationStatus VerificationStatus { get; set; } = VerificationStatus.Pending;

        [Required]
        public DateTime UploadedAt { get; set; } = DateTime.Now;

        public DateTime? VerifiedAt { get; set; }

        [ForeignKey("AssignedToOfficer")]
        public int? AssignedToOfficerId { get; set; }
        public User? AssignedToOfficer { get; set; }

        [MaxLength(500)]
        public string? Remarks { get; set; }
    }
}
