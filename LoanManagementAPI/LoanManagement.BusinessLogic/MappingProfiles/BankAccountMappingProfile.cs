using AutoMapper;
using LoanManagement.BusinessLogic.DTOs.Request;
using LoanManagement.BusinessLogic.DTOs.Response;
using LoanManagement.DataAccess.Models;

namespace LoanManagement.BusinessLogic.MappingProfiles
{
    public class BankAccountMappingProfile : Profile
    {
        public BankAccountMappingProfile()
        {
            CreateMap<BankAccountRequestDto, BankAccount>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.UserId, opt => opt.Ignore())
                .ForMember(dest => dest.VerificationStatus, opt => opt.MapFrom(src => DataAccess.Models.Enums.VerificationStatus.Pending))
                .ForMember(dest => dest.IsPrimary, opt => opt.MapFrom(src => false))
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());

            CreateMap<BankAccount, BankAccountResponseDto>();
        }
    }
}