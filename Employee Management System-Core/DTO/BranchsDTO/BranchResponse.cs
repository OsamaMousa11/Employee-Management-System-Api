using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Management_System_Core.DTO.BranchsDto
{
    public class BranchResponse
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public Guid DepartmentId { get; set; }
        public string DepartmentName { get; set; }
    }
}
