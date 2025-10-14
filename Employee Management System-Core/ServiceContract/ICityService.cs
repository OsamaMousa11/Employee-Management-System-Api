using Employee_Management_System_Core.DTO.BranchsDto;
using Employee_Management_System_Core.DTO.CityDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Management_System_Core.ServiceContract
{
    public  interface ICityService
    {
        Task<CityResponse> CreateCityAsync(CityAddRequest? request);
        Task<CityResponse?> GetCityByIdAsync(Guid id);
        Task<List<CityResponse>> GetAllCitiedAsync();
        Task<CityResponse> UpdateCityAsync(CityUpdateRequest? Updaterequest);
        Task<bool> CheckNameExistsAsync(string name);
        Task<bool> DeleteCityAsync(Guid id);
    }
}
