using Employee_Management_System_Core.DTO.BranchsDto;
using Employee_Management_System_Core.DTO.DepartmentDTO;
using Employee_Management_System_Core.DTO.EmployeeDTO;
using Employee_Management_System_Core.DTO.GeneralDepartmentDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Management_System_Core.ServiceContract
{
   public interface IEmployeeService
    {
        Task<EmployeeResponse> CreateEmployeeAsync(EmployeeAddRequest? request);
        Task<EmployeeResponse?> GetEmployeeByIdAsync(Guid id);

        Task<List<EmployeeResponse>> GetAllEmployeesAsync();
        Task<EmployeeResponse?> UpdateEmployeeAsync(EmployeeUpdateRequest? request);
        Task<bool> CheckNameExistsAsync(string name);
        Task<bool> DeleteEmployeeAsync(Guid id);
    }
}
