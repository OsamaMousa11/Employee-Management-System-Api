using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Management_System_Core.DTO.BranchsDTO
{
    public class BranchUpdateRequest
    {

        [Required]
        public Guid Id { get; set; }

        [Required(ErrorMessage = "Branch name can't be blank")]
        public string? Name { get; set; }

        [Required(ErrorMessage = "Department is required")]
        public Guid DepartmentId { get; set; }
    }
}
