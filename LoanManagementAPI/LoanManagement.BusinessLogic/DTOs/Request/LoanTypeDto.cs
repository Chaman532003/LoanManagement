using System.ComponentModel.DataAnnotations;

namespace LoanManagement.BusinessLogic.DTOs.Request
{
    public class LoanTypeDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required, Range(0.01, 50)]
        public decimal InterestRate { get; set; }

        [Required, Range(1, 360)]
        public int MinTenure { get; set; }

        [Required, Range(1, 360)]
        public int MaxTenure { get; set; }

        [Required]
        public decimal MinAmount { get; set; }

        [Required]
        public decimal MaxAmount { get; set; }

        [Required, Range(0, 10)]
        public decimal ProcessingFee { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
