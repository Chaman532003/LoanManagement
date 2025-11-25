using AutoMapper;
using LoanManagement.BusinessLogic.Interfaces;
using LoanManagement.DataAccess.Repositories;
using LoanManagement.DataAccess.Models;
using LoanManagement.DataAccess.Models.Enums;

namespace LoanManagement.BusinessLogic.Services
{
    public class RoleService : IRoleService
    {
        private readonly RoleRepository _roleRepository;
        private readonly IMapper _mapper;

        public RoleService(RoleRepository roleRepository, IMapper mapper)
        {
            _roleRepository = roleRepository;
            _mapper = mapper;
        }

        public async Task<Role?> GetRoleByIdAsync(int roleId)
        {
            return await _roleRepository.GetByIdAsync(roleId);
        }

        public async Task<IEnumerable<Role>> GetAllRolesAsync()
        {
            return await _roleRepository.GetAllAsync();
        }

        public async Task<Role?> GetRoleByNameAsync(string roleName)
        {
            if (Enum.TryParse<RoleType>(roleName, out var roleType))
            {
                return await _roleRepository.GetByNameAsync(roleType);
            }
            return null;
        }
    }
}