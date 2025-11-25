namespace LoanManagement.BusinessLogic.DTOs.Response
{
    public class UserResponseDto
    {
        public int UserId { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = string.Empty;
        public string? FatherName { get; set; }
        public string? Gender { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? PinCode { get; set; }
        public string? PanNumber { get; set; }
        public string? AadhaarNumber { get; set; }
        public string? EmploymentType { get; set; }
        public string? CompanyName { get; set; }
        public string? Designation { get; set; }
        public decimal? MonthlySalary { get; set; }
        public string Email { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string ReferralCode { get; set; } = null!;
        public string RoleName { get; set; } = null!;
        public string? ProfilePhoto { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; }
    }
}