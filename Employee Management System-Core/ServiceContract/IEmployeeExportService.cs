using Employee_Management_System_Core.Domain.Entites;
using Employee_Management_System_Core.DTO.EmployeeDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Management_System_Core.ServiceContract
{
    public interface IEmployeeExportService
    {
        Task<byte[]> ExportEmployeesToPdfAsync(IEnumerable<EmployeeResponse> employees);
        Task<byte[]> ExportEmployeesToExcelAsync(IEnumerable<EmployeeResponse> employees);
        Task<byte[]> ExportEmployeesToCsvAsync(IEnumerable<EmployeeResponse> employees);
    }
}
