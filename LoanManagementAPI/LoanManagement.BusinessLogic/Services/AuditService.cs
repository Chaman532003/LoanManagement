using AutoMapper;
using LoanManagement.BusinessLogic.Interfaces;
using LoanManagement.DataAccess.Interfaces;
using LoanManagement.DataAccess.Models;

namespace LoanManagement.BusinessLogic.Services
{
    public class AuditService : IAuditService
    {
        private readonly IAuditLogRepository _auditRepository;
        private readonly IMapper _mapper;

        public AuditService(IAuditLogRepository auditRepository, IMapper mapper)
        {
            _auditRepository = auditRepository;
            _mapper = mapper;
        }

        public async Task LogActionAsync(string actionType, int performedBy, string description)
        {
            var auditLog = new AuditLog
            {
                ActionType = actionType,
                PerformedBy = performedBy,
                Description = description
            };

            await _auditRepository.AddAsync(auditLog);
        }

        public async Task<IEnumerable<AuditLog>> GetAuditLogsAsync(DateTime? startDate = null, DateTime? endDate = null)
        {
            if (startDate.HasValue && endDate.HasValue)
            {
                return await _auditRepository.GetByDateRangeAsync(startDate.Value, endDate.Value);
            }
            return await _auditRepository.GetAllAsync();
        }

        public async Task<IEnumerable<AuditLog>> GetUserAuditLogsAsync(int userId)
        {
            return await _auditRepository.GetByUserIdAsync(userId);
        }

        public async Task<IEnumerable<AuditLog>> GetActionAuditLogsAsync(string actionType)
        {
            return await _auditRepository.GetByActionTypeAsync(actionType);
        }
    }
}