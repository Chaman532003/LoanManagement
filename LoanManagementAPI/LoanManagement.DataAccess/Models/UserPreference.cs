using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LoanManagement.DataAccess.Models
{
    public class UserPreference
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("User"), Range(1, int.MaxValue)]
        public int UserId { get; set; }

        [Required, MaxLength(50)]
        public string Key { get; set; } = string.Empty;

        [Required, MaxLength(500)]
        public string Value { get; set; } = string.Empty;

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Required]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation property
        public User User { get; set; } = null!;
    }
}