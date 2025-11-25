namespace LoanManagement.BusinessLogic.DTOs.Response
{
    public class PaymentResponseDto
    {
        public int LoanPaymentId { get; set; }
        public int EMI_Number { get; set; }
        public decimal AmountPaid { get; set; }
        public DateTime PaymentDate { get; set; }
        public string PaymentMode { get; set; } = null!;
        public string PaymentStatus { get; set; } = null!;
        public string TransactionReference { get; set; } = null!;
    }
}