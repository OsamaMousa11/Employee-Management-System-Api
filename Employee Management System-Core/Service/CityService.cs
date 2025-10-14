using AutoMapper;
using Employee_Management_System_Core.Domain.Entites;
using Employee_Management_System_Core.Domain.IRepositoryContract;
using Employee_Management_System_Core.DTO.BranchsDto;
using Employee_Management_System_Core.DTO.BranchsDTO;
using Employee_Management_System_Core.DTO.CityDTO;
using Employee_Management_System_Core.Helper;
using Employee_Management_System_Core.ServiceContract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Management_System_Core.Service
{
    public class CityService : ICityService
    { 
        private readonly  ICityRepository _cityRepository;
        private readonly IMapper _mapper;

        public CityService(ICityRepository cityRepository, IMapper mapper)
        {
            _cityRepository = cityRepository;
            _mapper = mapper;
        }

        public  async Task<bool> CheckNameExistsAsync(string name)
        {
        
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name cannot be null or empty.", nameof(name));

            return await _cityRepository.ExistsAsync(x => x.name.ToLower() == name.ToLower());
        
        }

        public  async Task<CityResponse> CreateCityAsync(CityAddRequest? request)
        {
            if (request == null)
                throw new ArgumentNullException(nameof(request));

            ValidationHelper.ValidateModel(request);

            var CityEntity = _mapper.Map<City>(request);
            CityEntity.Id = Guid.NewGuid();
            var CreatedCity = await _cityRepository.CreateAsync(CityEntity);
            return _mapper.Map<CityResponse>(CreatedCity);
        }

        public  async Task<bool> DeleteCityAsync(Guid id)
        {
            if (id == Guid.Empty)
                throw new ArgumentNullException(nameof(id));

            var city= await _cityRepository.GetByIdAsync(id);
            if (city == null)
                return false;

            await _cityRepository.DeleteAsync(city);
            return true;
        }

        public  async Task<List<CityResponse>> GetAllCitiedAsync()
        {
            var cities = await _cityRepository.GetAllAsync();
            if (cities.Count == 0)
                return new List<CityResponse>();
            return _mapper.Map<List<CityResponse>>(cities);
        }

        public  async Task<CityResponse?> GetCityByIdAsync(Guid id)
        {
            if (id == Guid.Empty)
                throw new ArgumentNullException(nameof(id));
            var city = await _cityRepository.GetByIdAsync(id);
            if (city == null)
                return null;
            return _mapper.Map<CityResponse>(city);
        }

        public async  Task<CityResponse?> UpdateCityAsync(CityUpdateRequest? Updaterequest)
        {
            if (Updaterequest == null)
                throw new ArgumentNullException(nameof(Updaterequest));

            ValidationHelper.ValidateModel(Updaterequest);

            var existingCity = await _cityRepository.GetByIdAsync(Updaterequest.Id);
            if (existingCity == null)
                return null;

            _mapper.Map(Updaterequest, existingCity);
            var updatedCity = await _cityRepository.UpdateAsync(existingCity);
            return _mapper.Map<CityResponse>(updatedCity);
        }
    }
}
