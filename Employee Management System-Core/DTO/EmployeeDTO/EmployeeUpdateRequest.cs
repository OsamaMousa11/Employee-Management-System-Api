using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Management_System_Core.DTO.EmployeeDTO
{
    public class EmployeeUpdateRequest
    {
        [Required]
        public Guid Id { get; set; }

        [Required]
        public string FullName { get; set; }
        public string? JobName { get; set; }
        public string? Address { get; set; }
        public decimal? Salary { get; set; }
        public string? Telephone { get; set; }
        public string? Photo { get; set; }
        public string? Other { get; set; }

        public Guid BranchId { get; set; }
        public Guid GeneralDepartmentId { get; set; }
        public Guid TownId { get; set; }
        public Guid DepartmentId { get; set; }
    }
}
