using AutoMapper;
using LoanManagement.DataAccess.Models;
using LoanManagement.BusinessLogic.DTOs.Request;
using LoanManagement.BusinessLogic.DTOs.Response;
using LoanManagement.DataAccess.Models.Enums;

namespace LoanManagement.BusinessLogic.MappingProfiles
{
    public class PaymentMappingProfile : Profile
    {
        public PaymentMappingProfile()
        {
            CreateMap<PaymentDto, LoanPayment>()
                .ForMember(dest => dest.LoanPaymentId, opt => opt.Ignore())
                .ForMember(dest => dest.LoanId, opt => opt.Ignore())
                .ForMember(dest => dest.PaymentDate, opt => opt.Ignore())
                .ForMember(dest => dest.PaymentStatus, opt => opt.MapFrom(src => PaymentStatus.Paid))
                .ForMember(dest => dest.AmountPaid, opt => opt.MapFrom(src => src.Amount));

            CreateMap<LoanPayment, PaymentResponseDto>()
                .ForMember(dest => dest.EMI_Number, opt => opt.MapFrom(src => src.EMISchedule!.EMI_Number));
        }
    }
}