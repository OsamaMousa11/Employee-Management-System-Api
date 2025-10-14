using Employee_Management_System_Core.DTO.BranchsDto;
using Employee_Management_System_Core.DTO.BranchsDTO;
using Employee_Management_System_Core.DTO.CityDTO;

using Employee_Management_System_Core.DTO.CountryDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Management_System_Core.ServiceContract
{
    public interface ICountryService
    {
        Task<CountryResponse> CreateCountryAsync(CountryAddRequest? request);
        Task<CountryResponse?> GetCountyByIdAsync(Guid id);
        Task<List<CountryResponse>> GetAllCountriesAsync();
        Task<CountryResponse> UpdateCountryAsync(CountryUpdateRequest? Updaterequest);
        Task<bool> CheckNameExistsAsync(string name);
        Task<bool> DeleteCountryAsync(Guid id);
    }
}
