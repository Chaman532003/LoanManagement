using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LoanManagement.DataAccess.Models.Enums;

namespace LoanManagement.DataAccess.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [Required, MaxLength(50), RegularExpression(@"^[a-zA-Z\s.'-]+$", ErrorMessage = "Invalid name format")]
        public string FirstName { get; set; } = null!;
        
        [MaxLength(50), RegularExpression(@"^[a-zA-Z\s.'-]+$", ErrorMessage = "Invalid name format")]
        public string LastName { get; set; } = string.Empty;
        
        [MaxLength(50), RegularExpression(@"^[a-zA-Z\s.'-]+$", ErrorMessage = "Invalid name format")]
        public string? FatherName { get; set; }
        
        [MaxLength(10)]
        public string? Gender { get; set; }
        
        [Required, EmailAddress, RegularExpression(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$", ErrorMessage = "Invalid email format")]
        public string Email { get; set; } = null!;

        [Required, MaxLength(15), RegularExpression(@"^[6-9]\d{9}$", ErrorMessage = "Invalid phone number")]
        public string PhoneNumber { get; set; } = null!;

        [Required, MaxLength(128)]
        public string PasswordHash { get; set; } = null!;      

        [ForeignKey("Role"), Range(1, int.MaxValue)]
        public int RoleId { get; set; }
        public Role? Role { get; set; }

        // Personal Details
        public DateTime? DateOfBirth { get; set; }
        
        [MaxLength(500)]
        public string? Address { get; set; }
        
        [MaxLength(50)]
        public string? City { get; set; }
        
        [MaxLength(50)]
        public string? State { get; set; }
        
        [StringLength(6), RegularExpression(@"^[1-9][0-9]{5}$")]
        public string? PinCode { get; set; }
        
        // Employment Details
        public EmploymentType? EmploymentType { get; set; }
        
        [MaxLength(200)]
        public string? CompanyName { get; set; }
        
        [MaxLength(100)]
        public string? Designation { get; set; }
        
        [Range(0, double.MaxValue)]
        public decimal? MonthlySalary { get; set; }
        
        // Credit Score (Calculated)
        [Range(300, 900)]
        public int? CreditScore { get; set; }
        
        public DateTime? CreditScoreUpdatedAt { get; set; }

        [MaxLength(2097152)] // 2MB limit
        public byte[]? ProfilePhoto { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;

        // Navigation properties
        public ICollection<LoanApplication> LoanApplications { get; set; } = new List<LoanApplication>();
        public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
        public ICollection<SupportTicket> SupportTickets { get; set; } = new List<SupportTicket>();
        public ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();
        public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
        public ICollection<UserPreference> UserPreferences { get; set; } = new List<UserPreference>();
        public ICollection<BankAccount> BankAccounts { get; set; } = new List<BankAccount>();
    }
}
