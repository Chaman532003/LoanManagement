using System.ComponentModel.DataAnnotations;

namespace LoanManagement.BusinessLogic.DTOs.Request
{
    public class UserIdDto
    {
        [Required, Range(1, int.MaxValue)]
        public int UserId { get; set; }
    }
}