using LoanManagement.BusinessLogic.DTOs.Common;

namespace LoanManagement.BusinessLogic.Interfaces
{
    public interface IOcrService
    {
        Task<AadhaarDataDto> ExtractAadhaarDataAsync(byte[] imageData);
        Task<PanDataDto> ExtractPanDataAsync(byte[] imageData);
    }
}