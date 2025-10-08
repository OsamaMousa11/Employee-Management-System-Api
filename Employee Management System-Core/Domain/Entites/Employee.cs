 

namespace Employee_Management_System_Core.Domain.Entites
{
    public class Employee:BaseEntity
    {

        public string? CivilId { get; set; }
        public string? FileNumber { get; set; }
        public string? FullName { get; set; }
        public string? JobName { get; set; }
        public string? Address { get; set; }
        public decimal? Salary { get; set; }
        public string? Telephone { get; set; }
        public string? Photo { get; set; }
        public string ? Other { get; set; }
         
        public Guid BranchId{ get; set; }
        public Branch? Branch { get; set; }      
        public Guid GeneralDepartmentId { get; set; }
        public GeneralDepartment? GeneralDepartment { get; set; }

        public Guid TownId { get; set; }
        public Town? Town { get; set; }

        public Guid DepartmentId { get; set; } 
        public Department? Department { get; set; }


    }
}
