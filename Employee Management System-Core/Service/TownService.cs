using AutoMapper;
using Employee_Management_System_Core.Domain.Entites;
using Employee_Management_System_Core.Domain.IRepositoryContract;
using Employee_Management_System_Core.DTO.BranchsDto;
using Employee_Management_System_Core.DTO.BranchsDTO;
using Employee_Management_System_Core.DTO.CityDTO;
using Employee_Management_System_Core.DTO.TwonDto;
using Employee_Management_System_Core.DTO.TwonDTO;
using Employee_Management_System_Core.DTO.TwonDto;
using Employee_Management_System_Core.Helper;
using Employee_Management_System_Core.ServiceContract;
using Employee_Management_System_Core.DTO.GeneralDepartmentDTO;
using System.Web.Mvc;



namespace Employee_Management_System_Core.Service
{
    public class TownService : ITwonService
    {  
        private readonly IMapper _mapper;
        private readonly ITwonRepository _repository;
        public TownService(ITwonRepository  twonRepository , IMapper mapper)
            
        {
            _mapper= mapper;
            _repository= twonRepository;

        }
        public  async Task<TwonResponse> CreateTwonAsync(TwonAddRequest? request)
        {
            if (request == null)
                throw new ArgumentNullException(nameof(request));

            ValidationHelper.ValidateModel(request);

            var TwonEntity = _mapper.Map<Town>(request);
            TwonEntity.Id = Guid.NewGuid();
            var CreatedTwon = await _repository.CreateAsync(TwonEntity);
            return _mapper.Map<TwonResponse>(CreatedTwon);
        }



        public async  Task<bool> DeleteTwonAsync(Guid id)
        {

            if (id == Guid.Empty)
                throw new ArgumentNullException(nameof(id));

            var Town = await _repository.GetByIdAsync(id);
            if (Town == null)
                return false;

            await _repository.DeleteAsync(Town);
            return true;
        }

        public async Task<List<TwonResponse>> GetAllTwonsAsync()
        {
            var Twons = await _repository.GetAllAsync();
            if (Twons.Count == 0)
                return new List<TwonResponse>();
            return _mapper.Map<List<TwonResponse>>(Twons);
        }

        public  async Task<TwonResponse?> GetTwonByIdAsync(Guid id)
        {
            if (id == Guid.Empty)
                throw new ArgumentNullException(nameof(id));
            var city = await _repository.GetByIdAsync(id);
            if (city == null)
                return null;
            return _mapper.Map<TwonResponse>(city);
        }

        public async Task<TwonResponse> UpdateTwonAsync(TwonUpdateRequest? Updaterequest)
        {
            if (Updaterequest == null)
                throw new ArgumentNullException(nameof(Updaterequest));

            ValidationHelper.ValidateModel(Updaterequest);

            var existingCity = await _repository.GetByIdAsync(Updaterequest.Id);
            if (existingCity == null)
                return null;

            _mapper.Map(Updaterequest, existingCity);
            var updatedCity = await _repository.UpdateAsync(existingCity);
            return _mapper.Map<TwonResponse>(updatedCity);
        }
      

        public async Task<bool> CheckNameExistsAsync(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name cannot be null or empty.", nameof(name));

            return await _repository.ExistsAsync(x => x.name.ToLower() == name.ToLower());
        }
    }
}
