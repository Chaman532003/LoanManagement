using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LoanManagement.DataAccess.Models.Enums;

namespace LoanManagement.DataAccess.Models
{
    public class Role
    {
        [Key]
        public int RoleId { get; set; }

        public RoleType RoleName { get; set; }

        // Navigation properties
        public ICollection<User> Users { get; set; } = new List<User>();
    }
}
