using LoanManagement.BusinessLogic.DTOs.Request;
using LoanManagement.BusinessLogic.DTOs.Response;

namespace LoanManagement.BusinessLogic.Interfaces
{
    public interface ILoanEligibilityService
    {
        Task<LoanEligibilityResponseDto> CalculateEligibilityAsync(int userId, LoanEligibilityRequestDto request);
        Task<int> CalculateCreditScoreAsync(int userId);
        decimal CalculateEMI(decimal loanAmount, decimal interestRate, int tenureMonths);
        Task<decimal> GetMaxEligibleAmountAsync(int userId);
    }
}