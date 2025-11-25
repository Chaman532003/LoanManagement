using LoanManagement.DataAccess.Data;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;

namespace LoanManagementAPI.HealthChecks
{
    public class DatabaseHealthCheck : IHealthCheck
    {
        private readonly LoanManagementDbContext _context;

        public DatabaseHealthCheck(LoanManagementDbContext context)
        {
            _context = context;
        }

        public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
        {
            try
            {
                await _context.Database.CanConnectAsync(cancellationToken);
                
                // Test a simple query
                var userCount = await _context.Users.CountAsync(cancellationToken);
                
                return HealthCheckResult.Healthy($"Database is healthy. Users: {userCount}");
            }
            catch (Exception ex)
            {
                return HealthCheckResult.Unhealthy("Database connection failed", ex);
            }
        }
    }
}