namespace LoanManagement.BusinessLogic.DTOs.Response
{
    public class LoginResponseDto
    {
        public string Token { get; set; } = null!;
        public UserResponseDto User { get; set; } = null!;
        public DateTime ExpiresAt { get; set; }
    }
}