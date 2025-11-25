using LoanManagement.DataAccess.Models.Enums;

namespace LoanManagement.BusinessLogic.DTOs.Response
{
    public class SupportTicketResponseDto
    {
        public int TicketId { get; set; }
        public int UserId { get; set; }
        public string Subject { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public TicketStatus Status { get; set; }
        public string Priority { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime? ResolvedAt { get; set; }
        public string? Resolution { get; set; }
    }
}