using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Management_System_Core.DTO.DepartmentDTO
{
    public class DepartmentAddRequest
    {
        [Required(ErrorMessage = "Branch name can't be blank")]
        public string? Name { get; set; }

        [Required(ErrorMessage = "GeneralDepartmen is required")]
        public Guid GeneralDepartmentId { get; set; }
    }
}
