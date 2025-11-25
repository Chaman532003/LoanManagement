using System.ComponentModel.DataAnnotations;

namespace LoanManagement.BusinessLogic.DTOs.Request
{
    public class UpdateUserDto
    {
        [Required, MaxLength(50), RegularExpression(@"^[a-zA-Z\s.'-]+$", ErrorMessage = "Invalid name format")]
        public string FirstName { get; set; } = null!;

        [MaxLength(50), RegularExpression(@"^[a-zA-Z\s.'-]+$", ErrorMessage = "Invalid name format")]
        public string LastName { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Address { get; set; }

        [Required, MaxLength(15), RegularExpression(@"^[6-9]\d{9}$", ErrorMessage = "Invalid phone number")]
        public string PhoneNumber { get; set; } = null!;

        [MaxLength(2097152)]
        public byte[]? ProfilePhoto { get; set; }
    }
}