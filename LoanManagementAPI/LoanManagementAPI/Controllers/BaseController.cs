using Microsoft.AspNetCore.Mvc;
using LoanManagement.BusinessLogic.DTOs.Common;
using AutoMapper;

namespace LoanManagementAPI.Controllers
{
    [ApiController]
    public abstract class BaseController : ControllerBase
    {
        protected readonly IMapper _mapper;

        protected BaseController(IMapper mapper)
        {
            _mapper = mapper;
        }

        protected ActionResult<T> CreatedAtActionWithDto<T>(string actionName, IdDto idDto, T response)
        {
            return CreatedAtAction(actionName, new { idDto }, response);
        }
    }
}