using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Management_System_Core.DTO.AuthenticationDTO
{
    public class AddRoleDTO
    {
        [Required]
        public Guid UserID { get; set; }
        [Required]

        public string RoleName { get; set; } = string.Empty;
    }
}
