using LoanManagement.DataAccess.Models.Enums;

namespace LoanManagement.BusinessLogic.DTOs.Response
{
    public class EMIScheduleResponseDto
    {
        public int EMIId { get; set; }
        public int LoanId { get; set; }
        public int EMINumber { get; set; }
        public DateTime DueDate { get; set; }
        public decimal PrincipalComponent { get; set; }
        public decimal InterestComponent { get; set; }
        public decimal TotalEMI { get; set; }
        public decimal RemainingBalance { get; set; }
        public EMIStatus Status { get; set; }
        public DateTime? PaidDate { get; set; }
    }
}