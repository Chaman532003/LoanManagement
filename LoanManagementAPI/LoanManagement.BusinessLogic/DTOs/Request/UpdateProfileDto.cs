using System.ComponentModel.DataAnnotations;

namespace LoanManagement.BusinessLogic.DTOs.Request
{
    public class UpdateProfileDto
    {
        [MaxLength(50), RegularExpression(@"^[a-zA-Z\s.'-]+$", ErrorMessage = "Invalid name format")]
        public string? LastName { get; set; }
        
        [MaxLength(50), RegularExpression(@"^[a-zA-Z\s.'-]+$", ErrorMessage = "Invalid name format")]
        public string? FatherName { get; set; }
        
        [MaxLength(10)]
        public string? Gender { get; set; }
        
        public DateTime? DateOfBirth { get; set; }
        
        [MaxLength(500)]
        public string? Address { get; set; }
        
        [MaxLength(50)]
        public string? City { get; set; }
        
        [MaxLength(50)]
        public string? State { get; set; }
        
        [StringLength(6), RegularExpression(@"^[1-9][0-9]{5}$", ErrorMessage = "Invalid pin code")]
        public string? PinCode { get; set; }
        
        [StringLength(10), RegularExpression(@"^[A-Z]{5}[0-9]{4}[A-Z]$", ErrorMessage = "Invalid PAN number")]
        public string? PanNumber { get; set; }
        
        [StringLength(12), RegularExpression(@"^[0-9]{12}$", ErrorMessage = "Invalid Aadhaar number")]
        public string? AadhaarNumber { get; set; }
        
        public string? EmploymentType { get; set; }
        
        [MaxLength(200)]
        public string? CompanyName { get; set; }
        
        [MaxLength(100)]
        public string? Designation { get; set; }
        
        [Range(0, double.MaxValue)]
        public decimal? MonthlySalary { get; set; }
    }
}
