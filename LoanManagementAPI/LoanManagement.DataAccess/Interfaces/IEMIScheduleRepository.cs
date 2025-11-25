using LoanManagement.DataAccess.Models;

namespace LoanManagement.DataAccess.Interfaces
{
    public interface IEMIScheduleRepository
    {
        Task<EMISchedule?> GetByIdAsync(int id);
        Task<IEnumerable<EMISchedule>> GetAllAsync();

        Task<EMISchedule> AddAsync(EMISchedule entity);
        Task UpdateAsync(EMISchedule entity);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<IEnumerable<EMISchedule>> GetByLoanIdAsync(int loanId);
        Task<IEnumerable<EMISchedule>> GetOverdueEMIsAsync();
        Task<IEnumerable<EMISchedule>> GetUpcomingEMIsAsync(DateTime date);
        Task<IEnumerable<EMISchedule>> GetUpcomingByUserIdAsync(int userId);
        Task<IEnumerable<EMISchedule>> GetOverdueByUserIdAsync(int userId);
        Task<IEnumerable<EMISchedule>> GetByUserIdAsync(int userId);
    }
}