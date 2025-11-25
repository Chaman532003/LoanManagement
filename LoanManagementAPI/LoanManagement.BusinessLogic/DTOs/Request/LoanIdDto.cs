using System.ComponentModel.DataAnnotations;

namespace LoanManagement.BusinessLogic.DTOs.Request
{
    public class LoanIdDto
    {
        [Required, Range(1, int.MaxValue)]
        public int LoanId { get; set; }
    }
}