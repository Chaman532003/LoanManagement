namespace LoanManagement.BusinessLogic.DTOs.Response
{
    public class AuditLogResponseDto
    {
        public int LogId { get; set; }
        public int PerformedBy { get; set; }
        public string ActionType { get; set; } = string.Empty;
        public string TableName { get; set; } = string.Empty;
        public int? RecordId { get; set; }
        public string? OldValues { get; set; }
        public string? NewValues { get; set; }
        public DateTime ActionDate { get; set; }
    }
}