using System.ComponentModel.DataAnnotations;

namespace LoanManagement.BusinessLogic.DTOs.Request
{
    public class DateDto
    {
        [Required]
        public DateTime Date { get; set; }
    }
}