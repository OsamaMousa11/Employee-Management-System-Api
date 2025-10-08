using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Management_System_Core.DTO.DepartmentDTO
{
    public class DepartmentResponse
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public Guid GeneralDepartmentId { get; set; }
        public string GeneralDepartmentName { get; set; }
    }
}
