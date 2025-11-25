using LoanManagement.BusinessLogic.Interfaces;
using LoanManagement.BusinessLogic.DTOs.Request;
using LoanManagement.BusinessLogic.DTOs.Response;
using LoanManagement.DataAccess.Interfaces;
using Microsoft.Extensions.Logging;

namespace LoanManagement.BusinessLogic.Services
{
    public class LoanEligibilityService : ILoanEligibilityService
    {
        private readonly IUserRepository _userRepository;
        private readonly ILogger<LoanEligibilityService> _logger;

        public LoanEligibilityService(IUserRepository userRepository, ILogger<LoanEligibilityService> logger)
        {
            _userRepository = userRepository;
            _logger = logger;
        }

        public async Task<LoanEligibilityResponseDto> CalculateEligibilityAsync(int userId, LoanEligibilityRequestDto request)
        {
            _logger.LogInformation("Calculating loan eligibility for user: {UserId}", userId);
            
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                return new LoanEligibilityResponseDto
                {
                    IsEligible = false,
                    Message = "User not found"
                };
            }

            var creditScore = await CalculateCreditScoreAsync(userId);
            var maxEligible = await GetMaxEligibleAmountAsync(userId);
            var monthlyEMI = CalculateEMI(request.RequestedAmount, 12.0m, request.TenureMonths);

            var isEligible = creditScore >= 600 && request.RequestedAmount <= maxEligible;

            return new LoanEligibilityResponseDto
            {
                IsEligible = isEligible,
                MaxEligibleAmount = maxEligible,
                RequestedAmount = request.RequestedAmount,
                CreditScore = creditScore,
                MonthlyEMI = monthlyEMI,
                Message = isEligible ? "Eligible for loan" : "Not eligible - insufficient credit score or amount too high"
            };
        }

        public async Task<int> CalculateCreditScoreAsync(int userId)
        {
            _logger.LogInformation("Calculating credit score for user: {UserId}", userId);
            
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null) return 300;

            int score = 300; // Base score

            // Salary-based scoring
            if (user.MonthlySalary.HasValue)
            {
                score += (int)(user.MonthlySalary.Value / 1000 * 0.1m);
            }

            // Employment type scoring
            score += user.EmploymentType switch
            {
                DataAccess.Models.Enums.EmploymentType.Government => 100,
                DataAccess.Models.Enums.EmploymentType.PrivateMNC => 80,
                DataAccess.Models.Enums.EmploymentType.PrivateLocal => 50,
                _ => 20
            };

            // Age scoring (25-45 optimal)
            if (user.DateOfBirth.HasValue)
            {
                var age = DateTime.UtcNow.Year - user.DateOfBirth.Value.Year;
                if (age >= 25 && age <= 45) score += 50;
            }

            // Cap the score
            score = Math.Min(score, 850);
            
            // Update user's credit score
            user.CreditScore = score;
            user.CreditScoreUpdatedAt = DateTime.UtcNow;
            await _userRepository.UpdateAsync(user);

            return score;
        }

        public decimal CalculateEMI(decimal loanAmount, decimal interestRate, int tenureMonths)
        {
            var monthlyRate = interestRate / 12 / 100;
            var emi = (loanAmount * monthlyRate * (decimal)Math.Pow((double)(1 + monthlyRate), tenureMonths)) /
                      ((decimal)Math.Pow((double)(1 + monthlyRate), tenureMonths) - 1);
            
            return Math.Round(emi, 2);
        }

        public async Task<decimal> GetMaxEligibleAmountAsync(int userId)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user?.MonthlySalary == null) return 0;

            var creditScore = user.CreditScore ?? await CalculateCreditScoreAsync(userId);
            
            // Base eligibility: 60x monthly salary
            var baseAmount = user.MonthlySalary.Value * 60;
            
            // Credit score multiplier
            var multiplier = creditScore switch
            {
                >= 750 => 1.5m,
                >= 700 => 1.2m,
                >= 650 => 1.0m,
                >= 600 => 0.8m,
                _ => 0.5m
            };

            return Math.Round(baseAmount * multiplier, 0);
        }
    }
}