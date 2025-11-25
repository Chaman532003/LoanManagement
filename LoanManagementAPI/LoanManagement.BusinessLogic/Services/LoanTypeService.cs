using AutoMapper;
using LoanManagement.BusinessLogic.Interfaces;
using LoanManagement.DataAccess.Repositories;
using LoanManagement.DataAccess.Models;

namespace LoanManagement.BusinessLogic.Services
{
    public class LoanTypeService : ILoanTypeService
    {
        private readonly LoanTypeRepository _loanTypeRepository;
        private readonly IMapper _mapper;

        public LoanTypeService(LoanTypeRepository loanTypeRepository, IMapper mapper)
        {
            _loanTypeRepository = loanTypeRepository;
            _mapper = mapper;
        }

        public async Task<LoanType?> GetLoanTypeByIdAsync(int loanTypeId)
        {
            return await _loanTypeRepository.GetByIdAsync(loanTypeId);
        }

        public async Task<IEnumerable<LoanType>> GetAllLoanTypesAsync()
        {
            return await _loanTypeRepository.GetAllAsync();
        }

        public async Task<LoanType> CreateLoanTypeAsync(LoanType loanType)
        {
            return await _loanTypeRepository.AddAsync(loanType);
        }

        public async Task<bool> UpdateLoanTypeAsync(LoanType loanType)
        {
            await _loanTypeRepository.UpdateAsync(loanType);
            return true;
        }

        public async Task<bool> LoanTypeExistsAsync(int loanTypeId)
        {
            return await _loanTypeRepository.ExistsAsync(loanTypeId);
        }
    }
}