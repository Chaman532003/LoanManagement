using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using LoanManagement.BusinessLogic.DTOs.Response;
using LoanManagement.BusinessLogic.Interfaces;
using AutoMapper;

namespace LoanManagementAPI.Controllers
{
    [Route("api/[controller]")]
    public class LoanTypeController : BaseController
    {
        private readonly ILoanTypeService _loanTypeService;
        private readonly ILogger<LoanTypeController> _logger;

        public LoanTypeController(ILoanTypeService loanTypeService, IMapper mapper, ILogger<LoanTypeController> logger) : base(mapper)
        {
            _loanTypeService = loanTypeService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<LoanTypeResponseDto>>> GetAll()
        {
            _logger.LogInformation("Getting all loan types");
            var loanTypes = await _loanTypeService.GetAllLoanTypesAsync();
            var response = _mapper.Map<IEnumerable<LoanTypeResponseDto>>(loanTypes);
            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<LoanTypeResponseDto>> GetById(int id)
        {
            _logger.LogInformation("Getting loan type: {LoanTypeId}", id);
            var loanType = await _loanTypeService.GetLoanTypeByIdAsync(id);
            if (loanType == null) return NotFound();
            
            var response = _mapper.Map<LoanTypeResponseDto>(loanType);
            return Ok(response);
        }
    }
}