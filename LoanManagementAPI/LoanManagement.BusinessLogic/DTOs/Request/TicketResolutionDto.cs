using System.ComponentModel.DataAnnotations;

namespace LoanManagement.BusinessLogic.DTOs.Request
{
    public class TicketResolutionDto
    {
        [Required, StringLength(1000)]
        public string Resolution { get; set; } = string.Empty;
    }
}