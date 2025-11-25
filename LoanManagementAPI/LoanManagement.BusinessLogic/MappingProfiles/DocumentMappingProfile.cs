using AutoMapper;
using LoanManagement.DataAccess.Models;
using LoanManagement.BusinessLogic.DTOs.Request;
using LoanManagement.BusinessLogic.DTOs.Response;

namespace LoanManagement.BusinessLogic.MappingProfiles
{
    public class DocumentMappingProfile : Profile
    {
        public DocumentMappingProfile()
        {
            CreateMap<DocumentUploadRequestDto, DocumentUploadDto>();
            CreateMap<Document, DocumentResponseDto>()
                .ForMember(dest => dest.FilePath, opt => opt.MapFrom(src => $"/api/Document/download/{src.DocumentId}"));
        }
    }
}