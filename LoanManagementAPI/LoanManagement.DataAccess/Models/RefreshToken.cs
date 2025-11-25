using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LoanManagement.DataAccess.Models
{
    public class RefreshToken
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(256)]
        public string Token { get; set; } = string.Empty;

        [ForeignKey("User"), Range(1, int.MaxValue)]
        public int UserId { get; set; }

        [Required]
        public DateTime ExpiresAt { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public bool IsRevoked { get; set; } = false;

        [MaxLength(45)]
        public string? IpAddress { get; set; }

        [MaxLength(500)]
        public string? UserAgent { get; set; }

        public DateTime? LastUsedAt { get; set; }

        [MaxLength(256)]
        public string? ReplacedByToken { get; set; }

        [MaxLength(200)]
        public string? RevokedReason { get; set; }

        // Navigation property
        public User User { get; set; } = null!;
    }
}