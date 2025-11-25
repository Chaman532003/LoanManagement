using AutoMapper;
using LoanManagement.DataAccess.Models;
using LoanManagement.BusinessLogic.DTOs.Request;
using LoanManagement.DataAccess.Models.Enums;

namespace LoanManagement.BusinessLogic.MappingProfiles
{
    public class SupportMappingProfile : Profile
    {
        public SupportMappingProfile()
        {
            CreateMap<SupportTicketDto, SupportTicket>()
                .ForMember(dest => dest.TicketId, opt => opt.Ignore())
                .ForMember(dest => dest.UserId, opt => opt.Ignore())
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => TicketStatus.Open))
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.ResolvedAt, opt => opt.Ignore());
        }
    }
}