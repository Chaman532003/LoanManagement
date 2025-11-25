using System.ComponentModel.DataAnnotations;

namespace LoanManagement.BusinessLogic.DTOs.Common
{
    public class GenericArgument
    {
        [Required]
        public string argument { get; set; } = string.Empty;
    }
}