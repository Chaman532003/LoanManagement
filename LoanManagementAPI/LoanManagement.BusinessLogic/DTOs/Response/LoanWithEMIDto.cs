namespace LoanManagement.BusinessLogic.DTOs.Response
{
    public class LoanWithEMIDto
    {
        public int LoanId { get; set; }
        public NextEMIDto? NextEMI { get; set; }
        public int TotalPending { get; set; }
        public decimal TotalAmount { get; set; }
    }

    public class NextEMIDto
    {
        public int EMIId { get; set; }
        public decimal EMIAmount { get; set; }
        public DateTime DueDate { get; set; }
    }
}
