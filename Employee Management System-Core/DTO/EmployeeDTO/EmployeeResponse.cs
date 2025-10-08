using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Management_System_Core.DTO.EmployeeDTO
{
    public class EmployeeResponse
    {
        public Guid Id { get; set; }
     
        public string? FileNumber { get; set; }
        public string? FullName { get; set; }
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

        public string? BranchName { get; set; }
        public string? DepartmentName { get; set; }
        public string? TownName { get; set; }
        public string? GeneralDepartmentName { get; set; }
    }
}
