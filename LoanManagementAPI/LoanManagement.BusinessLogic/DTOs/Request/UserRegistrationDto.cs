using System.ComponentModel.DataAnnotations;

namespace LoanManagement.BusinessLogic.DTOs.Request
{
    public class UserRegistrationDto
    {
        [Required, MaxLength(50), RegularExpression(@"^[a-zA-Z\s.'-]+$", ErrorMessage = "Invalid name format")]
        public string FirstName { get; set; } = null!;

        [MaxLength(50), RegularExpression(@"^[a-zA-Z\s.'-]+$", ErrorMessage = "Invalid name format")]
        public string LastName { get; set; } = string.Empty;

        [Required, EmailAddress, RegularExpression(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$", ErrorMessage = "Invalid email format")]
        public string Email { get; set; } = null!;

        [Required, MaxLength(15), RegularExpression(@"^[6-9]\d{9}$", ErrorMessage = "Invalid phone number")]
        public string PhoneNumber { get; set; } = null!;

        [Required, MinLength(8), MaxLength(50)]
        public string Password { get; set; } = null!;

        [MaxLength(10), RegularExpression(@"^[A-Z0-9]{6,10}$", ErrorMessage = "Invalid referral code format")]
        public string? ReferralCode { get; set; }
    }
}