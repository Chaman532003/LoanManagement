using System.ComponentModel.DataAnnotations;

namespace LoanManagement.BusinessLogic.DTOs.Request
{
    public class SupportTicketDto
    {
        [Required, MaxLength(150), MinLength(5, ErrorMessage = "Subject must be at least 5 characters")]
        public string Subject { get; set; } = null!;

        [Required, MinLength(10, ErrorMessage = "Message must be at least 10 characters"), MaxLength(1000)]
        public string Message { get; set; } = null!;
    }
}