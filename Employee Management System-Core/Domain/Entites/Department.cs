using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Management_System_Core.Domain.Entites
{
    public  class Department : BaseEntity
    {
        public Guid GeneralDepartmentId { get; set; }
        public GeneralDepartment? GeneralDepartment { get; set; }

        public List<Branch>? Branches { get; set; }
    }
}
