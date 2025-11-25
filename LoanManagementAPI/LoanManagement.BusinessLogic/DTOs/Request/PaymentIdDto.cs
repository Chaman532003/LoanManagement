using System.ComponentModel.DataAnnotations;

namespace LoanManagement.BusinessLogic.DTOs.Request
{
    public class PaymentIdDto
    {
        [Required, Range(1, int.MaxValue)]
        public int PaymentId { get; set; }
    }
}