using System.ComponentModel.DataAnnotations;

namespace LoanManagement.BusinessLogic.DTOs.Request
{
    public class ChangePasswordDto
    {
        [Required, MinLength(8), MaxLength(50)]
        public string CurrentPassword { get; set; } = null!;

        [Required, MinLength(8), MaxLength(50)]
        public string NewPassword { get; set; } = null!;

        [Required, Compare("NewPassword", ErrorMessage = "Passwords do not match")]
        public string ConfirmPassword { get; set; } = null!;
    }
}