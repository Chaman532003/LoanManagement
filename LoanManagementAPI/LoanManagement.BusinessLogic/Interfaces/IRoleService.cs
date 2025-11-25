using LoanManagement.DataAccess.Models;

namespace LoanManagement.BusinessLogic.Interfaces
{
    public interface IRoleService
    {
        Task<Role?> GetRoleByIdAsync(int roleId);
        Task<IEnumerable<Role>> GetAllRolesAsync();
        Task<Role?> GetRoleByNameAsync(string roleName);
    }
}