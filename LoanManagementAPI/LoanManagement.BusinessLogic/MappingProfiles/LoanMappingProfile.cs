using AutoMapper;
using LoanManagement.DataAccess.Models;
using LoanManagement.BusinessLogic.DTOs.Request;
using LoanManagement.BusinessLogic.DTOs.Response;
using LoanManagement.DataAccess.Models.Enums;

namespace LoanManagement.BusinessLogic.MappingProfiles
{
    public class LoanMappingProfile : Profile
    {
        public LoanMappingProfile()
        {
            CreateMap<LoanApplicationDto, LoanApplication>()
                .ForMember(dest => dest.LoanApplicationId, opt => opt.Ignore())
                .ForMember(dest => dest.UserId, opt => opt.Ignore())
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => ApplicationStatus.Pending))
                .ForMember(dest => dest.AppliedDate, opt => opt.MapFrom(src => DateTime.Now))
                .ForMember(dest => dest.Remarks, opt => opt.MapFrom(src => src.Purpose));

            CreateMap<LoanApplicationRequestDto, LoanApplication>()
                .ForMember(dest => dest.LoanApplicationId, opt => opt.Ignore())
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => ApplicationStatus.Pending))
                .ForMember(dest => dest.AppliedDate, opt => opt.MapFrom(src => DateTime.Now))
                .ForMember(dest => dest.Remarks, opt => opt.MapFrom(src => src.Purpose));

            CreateMap<LoanApplicationRequestDto, LoanApplicationDto>();

            CreateMap<LoanApplication, LoanApplicationResponseDto>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => $"{src.User!.FirstName} {src.User.LastName}".Trim()))
                .ForMember(dest => dest.LoanTypeName, opt => opt.MapFrom(src => src.LoanType!.TypeName));

            CreateMap<LoanApprovalDto, LoanDetails>()
                .ForMember(dest => dest.LoanId, opt => opt.Ignore())
                .ForMember(dest => dest.StartDate, opt => opt.Ignore())
                .ForMember(dest => dest.EndDate, opt => opt.Ignore())
                .ForMember(dest => dest.LoanStatus, opt => opt.MapFrom(src => LoanStatus.Active))
                .ForMember(dest => dest.IsFullyPaid, opt => opt.MapFrom(src => false));

            CreateMap<LoanDetails, LoanDetailsResponseDto>()
                .ForMember(dest => dest.OutstandingAmount, opt => opt.Ignore());

            CreateMap<EMISchedule, EMIScheduleResponseDto>()
                .ForMember(dest => dest.TotalEMI, opt => opt.MapFrom(src => src.PrincipalComponent + src.InterestComponent));

            CreateMap<LoanType, LoanTypeResponseDto>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.TypeName))
                .ForMember(dest => dest.MinTenure, opt => opt.MapFrom(src => src.MinTenureMonths))
                .ForMember(dest => dest.MaxTenure, opt => opt.MapFrom(src => src.MaxTenureMonths));
        }
    }
}