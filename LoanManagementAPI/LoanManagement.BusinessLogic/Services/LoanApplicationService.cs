using AutoMapper;
using LoanManagement.BusinessLogic.Interfaces;
using LoanManagement.DataAccess.Interfaces;
using LoanManagement.DataAccess.Models;
using LoanManagement.DataAccess.Models.Enums;
using LoanManagement.BusinessLogic.DTOs.Request;
using Microsoft.Extensions.Logging;

namespace LoanManagement.BusinessLogic.Services
{
    public class LoanApplicationService : ILoanApplicationService
    {
        private readonly ILoanApplicationRepository _loanApplicationRepository;
        private readonly ILoanDetailsRepository _loanDetailsRepository;
        private readonly IEMIScheduleService _emiScheduleService;
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<LoanApplicationService> _logger;
        private readonly CibilScoreService _cibilScoreService;
        private readonly INotificationService _notificationService;

        public LoanApplicationService(
            ILoanApplicationRepository loanApplicationRepository,
            ILoanDetailsRepository loanDetailsRepository,
            IEMIScheduleService emiScheduleService,
            IUserRepository userRepository,
            IMapper mapper,
            ILogger<LoanApplicationService> logger,
            INotificationService notificationService)
        {
            _loanApplicationRepository = loanApplicationRepository;
            _loanDetailsRepository = loanDetailsRepository;
            _emiScheduleService = emiScheduleService;
            _userRepository = userRepository;
            _mapper = mapper;
            _logger = logger;
            _cibilScoreService = new CibilScoreService();
            _notificationService = notificationService;
        }

        public async Task<LoanApplication> SubmitApplicationAsync(int userId, LoanApplicationDto applicationDto)
        {
            // Get user details
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null) throw new Exception("User not found");

            // Calculate CIBIL score
            decimal monthlyIncome = user.MonthlySalary ?? 0;
            string employmentType = user.EmploymentType?.ToString() ?? "Salaried";
            var (cibilScore, category) = _cibilScoreService.CalculateCibilScore(monthlyIncome, employmentType, 0.8);

            // Get active loans count
            var existingApplications = await _loanApplicationRepository.GetByUserIdAsync(userId);
            var activeLoansCount = existingApplications.Count(a => a.Status == ApplicationStatus.Approved);

            // Determine max loans based on CIBIL score
            int maxLoans = cibilScore >= 750 ? 3 : cibilScore >= 650 ? 2 : 1;

            if (activeLoansCount >= maxLoans)
            {
                throw new Exception($"You have reached the maximum loan limit ({maxLoans} loans) for your credit score ({cibilScore}). Please improve your credit score or repay existing loans.");
            }

            var application = _mapper.Map<LoanApplication>(applicationDto);
            application.UserId = userId;
            
            return await _loanApplicationRepository.AddAsync(application);
        }

        public async Task<LoanApplication> SubmitApplicationAsync(LoanApplication application)
        {
            return await _loanApplicationRepository.AddAsync(application);
        }

        public async Task<bool> ApproveApplicationAsync(LoanApprovalDto approvalDto)
        {
            var application = await _loanApplicationRepository.GetByIdAsync(approvalDto.LoanApplicationId);
            if (application == null) return false;

            application.Status = ApplicationStatus.Approved;
            await _loanApplicationRepository.UpdateAsync(application);

            var loanDetails = _mapper.Map<LoanDetails>(approvalDto);
            loanDetails.TotalEMIs = application.TenureMonths;
            loanDetails.StartDate = DateTime.Now;
            loanDetails.EndDate = DateTime.Now.AddMonths(application.TenureMonths);
            await _loanDetailsRepository.AddAsync(loanDetails);

            // Auto-generate EMI schedule
            await _emiScheduleService.GenerateEMIScheduleAsync(
                loanDetails.LoanId, 
                loanDetails.SanctionedAmount, 
                loanDetails.InterestRate, 
                application.TenureMonths, 
                loanDetails.StartDate);

            // Send notification
            await _notificationService.SendLoanApprovalNotificationAsync(application.UserId, application);

            return true;
        }

        public async Task<bool> ApproveApplicationAsync(int applicationId, decimal sanctionedAmount, decimal interestRate)
        {
            var application = await _loanApplicationRepository.GetByIdAsync(applicationId);
            if (application == null) return false;

            application.Status = ApplicationStatus.Approved;
            await _loanApplicationRepository.UpdateAsync(application);

            var loanDetails = new LoanDetails
            {
                LoanApplicationId = applicationId,
                SanctionedAmount = sanctionedAmount,
                InterestRate = interestRate,
                TotalEMIs = application.TenureMonths,
                LoanStatus = LoanStatus.Active
            };

            await _loanDetailsRepository.AddAsync(loanDetails);
            
            // Send notification
            await _notificationService.SendLoanApprovalNotificationAsync(application.UserId, application);
            
            return true;
        }

        public async Task<bool> RejectApplicationAsync(int applicationId, string remarks)
        {
            var application = await _loanApplicationRepository.GetByIdAsync(applicationId);
            if (application == null) return false;

            application.Status = ApplicationStatus.Rejected;
            application.Remarks = remarks;
            await _loanApplicationRepository.UpdateAsync(application);
            
            // Send notification
            await _notificationService.SendLoanApprovalNotificationAsync(application.UserId, application);
            
            return true;
        }

        public async Task<LoanApplication?> GetApplicationByIdAsync(int applicationId)
        {
            return await _loanApplicationRepository.GetByIdAsync(applicationId);
        }

        public async Task<IEnumerable<LoanApplication>> GetApplicationsByUserAsync(int userId)
        {
            return await _loanApplicationRepository.GetByUserIdAsync(userId);
        }

        public async Task<IEnumerable<LoanApplication>> GetPendingApplicationsAsync()
        {
            return await _loanApplicationRepository.GetByStatusAsync(ApplicationStatus.Pending);
        }

        public async Task<IEnumerable<LoanApplication>> GetAllApplicationsAsync()
        {
            return await _loanApplicationRepository.GetAllAsync();
        }
    }
}