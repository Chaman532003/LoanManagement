using System.ComponentModel.DataAnnotations;

namespace LoanManagement.BusinessLogic.DTOs.Common
{
    public class IdDto
    {
        [Required, Range(1, int.MaxValue)]
        public int Id { get; set; }
    }
}