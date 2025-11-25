using System.ComponentModel.DataAnnotations;

namespace LoanManagement.BusinessLogic.DTOs.Request
{
    public class UpdateUserWithIdDto
    {
        [Required, Range(1, int.MaxValue)]
        public int UserId { get; set; }

        [StringLength(100)]
        public string? FirstName { get; set; }

        [StringLength(100)]
        public string? LastName { get; set; }

        [Phone]
        public string? PhoneNumber { get; set; }

        [StringLength(200)]
        public string? Address { get; set; }
    }
}