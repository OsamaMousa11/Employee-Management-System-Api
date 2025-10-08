using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Management_System_Core.DTO.GeneralDepartmentDTO
{
    public class GeneralDepartmentUpdateRequest
    {

        public Guid Id { get; set; }
        [Required(ErrorMessage = "Category name can't be blank")]
        public string? Name { get; set; }
    }
}
