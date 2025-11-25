using LoanManagement.BusinessLogic.DTOs.Common;

namespace LoanManagement.BusinessLogic.Interfaces
{
    public interface IUserProfileService
    {
        Task<bool> UpdateUserFromAadhaarAsync(int userId, AadhaarDataDto aadhaarData);
        Task<bool> UpdateUserFromPanAsync(int userId, PanDataDto panData);
        Task<UserProfileDto> GetUserProfileAsync(int userId);
    }
}