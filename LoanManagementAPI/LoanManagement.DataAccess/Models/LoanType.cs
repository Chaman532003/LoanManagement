using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanManagement.DataAccess.Models
{
    public class LoanType
    {
        [Key]
        public int LoanTypeId { get; set; }

        [Required, MaxLength(100)]
        public string TypeName { get; set; } = null!;

        [MaxLength(500)]
        public string? Description { get; set; }

        [Required]
        public decimal MinAmount { get; set; }

        [Required]
        public decimal MaxAmount { get; set; }

        [Required, Range(1, 360)]
        public int MinTenureMonths { get; set; }

        [Required, Range(1, 360)]
        public int MaxTenureMonths { get; set; }

        [Required, Range(0.01, 50.00)]
        public decimal InterestRate { get; set; }

        public decimal ProcessingFee { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        // Navigation properties
        public ICollection<LoanApplication> LoanApplications { get; set; } = new List<LoanApplication>();
    }
}
