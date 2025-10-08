using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Management_System_Core.Domain.Entites
{
    public  class BaseEntity
    {
        public Guid Id { get; set; }
        public string? name { get; set; }
        public List<Employee>? Employees { get; set; }

    }
}
