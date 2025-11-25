namespace LoanManagement.BusinessLogic.DTOs.Common
{
    public class PanDataDto
    {
        public string PanNumber { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string FatherName { get; set; } = string.Empty;
        public DateTime? DateOfBirth { get; set; }
    }
}