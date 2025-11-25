namespace LoanManagement.BusinessLogic.DTOs.Common
{
    public class AadhaarDataDto
    {
        public string AadhaarNumber { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public DateTime? DateOfBirth { get; set; }
        public string Gender { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
    }
}