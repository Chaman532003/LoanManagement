using LoanManagement.DataAccess.Models;
using LoanManagement.BusinessLogic.DTOs.Request;
using LoanManagement.BusinessLogic.DTOs.Response;

namespace LoanManagement.BusinessLogic.Interfaces
{
    public interface IPaymentService
    {
        Task<LoanPayment> ProcessPaymentAsync(PaymentDto paymentDto);
        Task<LoanPayment> ProcessPaymentAsync(int emiId, decimal amount, string paymentMode, string transactionReference);
        Task<LoanPayment?> GetPaymentByIdAsync(int paymentId);
        Task<IEnumerable<LoanPayment>> GetPaymentHistoryAsync(int loanId);
        Task<IEnumerable<EMISchedule>> GetOverdueEMIsAsync(int userId);
        Task<IEnumerable<EMISchedule>> GetUpcomingEMIsAsync(int userId, int days);
        Task<bool> MarkEMIAsPaidAsync(int emiId);
        Task<IEnumerable<object>> GetActiveLoansWithEMIAsync(int userId);
        Task<IEnumerable<object>> GetAllLoansWithEMIAsync(int userId);
        Task ProcessEMIPaymentAsync(int loanId, int emiScheduleId, decimal amount, string paymentMode, int userId);
    }
}