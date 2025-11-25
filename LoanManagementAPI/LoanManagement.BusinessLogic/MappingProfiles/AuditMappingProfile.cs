using AutoMapper;
using LoanManagement.DataAccess.Models;
using LoanManagement.BusinessLogic.DTOs.Response;

namespace LoanManagement.BusinessLogic.MappingProfiles
{
    public class AuditMappingProfile : Profile
    {
        public AuditMappingProfile()
        {
            CreateMap<AuditLog, AuditLogResponseDto>();
        }
    }
}