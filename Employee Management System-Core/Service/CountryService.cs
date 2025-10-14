using AutoMapper;
using Employee_Management_System_Core.Domain.Entites;
using Employee_Management_System_Core.Domain.IRepositoryContract;

using Employee_Management_System_Core.DTO.CountryDTO;
using Employee_Management_System_Core.Helper;
using Employee_Management_System_Core.ServiceContract;

namespace Employee_Management_System_Core.Service
{
    public class CountryService : ICountryService
    {
        private readonly ICountryRepository _countryRepository;
        private readonly IMapper _mapper;

        public CountryService(ICountryRepository countryRepository, IMapper mapper)
        {
            _mapper=mapper;
            _countryRepository=countryRepository;
        }

        public async Task<CountryResponse> CreateCountryAsync(CountryAddRequest? request)
        {
            if (request == null)
                throw new ArgumentNullException(nameof(request));

            ValidationHelper.ValidateModel(request);

            var CountryEntity = _mapper.Map<Country>(request);
            CountryEntity.Id = Guid.NewGuid();
            var CreatedCountry = await _countryRepository.CreateAsync(CountryEntity);
            return _mapper.Map <CountryResponse>(CreatedCountry);
        }

   
        public  async Task<bool> DeleteCountryAsync(Guid id)
        {

            if (id == Guid.Empty)
                throw new ArgumentNullException(nameof(id));

            var Country = await _countryRepository.GetByIdAsync(id);
            if (Country == null)
                return false;

            await _countryRepository.DeleteAsync(Country);
            return true;
        }

        public  async Task<List<CountryResponse>> GetAllCountriesAsync()
        {
            var Countries = await _countryRepository.GetAllAsync();
            if (Countries.Count == 0)
                return new List<CountryResponse>();
            return _mapper.Map<List<CountryResponse>>(Countries);
        }

        public async Task<CountryResponse?> GetCountyByIdAsync(Guid id)
        {
            if (id == Guid.Empty)
                throw new ArgumentNullException(nameof(id));
            var Country = await _countryRepository.GetByIdAsync(id);
            if (Country == null)
                return null;
            return _mapper.Map<CountryResponse>(Country);
        }

        public async Task<CountryResponse> UpdateCountryAsync(CountryUpdateRequest? Updaterequest)
        {
            if (Updaterequest == null)
                throw new ArgumentNullException(nameof(Updaterequest));

            ValidationHelper.ValidateModel(Updaterequest);

            var existingCountry = await _countryRepository.GetByIdAsync(Updaterequest.Id);
            if (existingCountry == null)
                return null;

            _mapper.Map(Updaterequest, existingCountry);
            var updatedCountry = await _countryRepository.UpdateAsync(existingCountry);
            return _mapper.Map<CountryResponse>(updatedCountry);
        }
        public async Task<bool> CheckNameExistsAsync(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name cannot be null or empty.", nameof(name));

            return await _countryRepository.ExistsAsync(x => x.name.ToLower() == name.ToLower());
        }
    }
}
