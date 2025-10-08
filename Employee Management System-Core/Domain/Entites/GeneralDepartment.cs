using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Management_System_Core.Domain.Entites
{
    public  class GeneralDepartment:BaseEntity
    {
        public List<Department>? Departments { get; set; }
   
    }
}
