using AutoMapper;
using Employee_Management_System_Core.Domain.Entites;
using Employee_Management_System_Core.Domain.IRepositoryContract;
using Employee_Management_System_Core.DTO.BranchsDto;
using Employee_Management_System_Core.DTO.GeneralDepartmentDTO;
using Employee_Management_System_Core.DTO.TwonDto;
using Employee_Management_System_Core.DTO.TwonDTO;
using Employee_Management_System_Core.Helper;
using Employee_Management_System_Core.ServiceContract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Management_System_Core.Service
{
    public class GeneralDepartmentService : IGenealDepartmentService
    {  private readonly IGenealDepartment   _generalDepartmentRepository;
        private readonly IMapper _mapper;

        public GeneralDepartmentService(IGenealDepartment generalDepartmentRepository , IMapper mapper)
        {
            _mapper=mapper;
            _generalDepartmentRepository=generalDepartmentRepository;
        }

        public async  Task<bool> CheckNameExistsAsync(string name)
        {
            if(string.IsNullOrWhiteSpace(name))
                throw new ArgumentNullException(nameof(name));
            return await _generalDepartmentRepository.ExistsAsync(x => x.name.ToLower() == name.ToLower());
        }

        public async Task<GeneralDepartmentResponse> CreateGeneralDepartmentAsync(GeneralDepartmentAddRequest? request)
        {
            if (request == null)
                throw new ArgumentNullException(nameof(request));

            ValidationHelper.ValidateModel(request);

            var GeneralDepartmentEntity = _mapper.Map<GeneralDepartment>(request);
            GeneralDepartmentEntity.Id = Guid.NewGuid();
            var CreatedGeneralDepartment = await _generalDepartmentRepository.CreateAsync(GeneralDepartmentEntity);
            return _mapper.Map<GeneralDepartmentResponse>(CreatedGeneralDepartment);
        }

        public async  Task<bool> DeleteGeneralDepartmentAsync(Guid id)
        {
            if (id == Guid.Empty)
                throw new ArgumentNullException(nameof(id));

            var GeneralDepartment = await _generalDepartmentRepository.GetByIdAsync(id);
            if (GeneralDepartment == null)
                return false;

            await _generalDepartmentRepository.DeleteAsync(GeneralDepartment);
            return true;
        }

        public async  Task<List<GeneralDepartmentResponse>> GetAllGeneralDepartmentAsync()
        {
            var GeneralDepartments = await _generalDepartmentRepository.GetAllAsync();
            if (GeneralDepartments.Count == 0)
                return new List<GeneralDepartmentResponse>();
            return _mapper.Map<List<GeneralDepartmentResponse>>(GeneralDepartments);
        }

        public  async Task<GeneralDepartmentResponse?> GetGeneralDepartmentyIdAsync(Guid id)
        {
            if (id == Guid.Empty)
                throw new ArgumentNullException(nameof(id));
            var GeneralDepartments = await _generalDepartmentRepository.GetByIdAsync(id);
            if (GeneralDepartments == null)
                return null;
            return _mapper.Map< GeneralDepartmentResponse>(GeneralDepartments);
        }

        public async  Task<GeneralDepartmentResponse> UpdateGeneralDepartmentAsync(GeneralDepartmentUpdateRequest? Updaterequest)
        {
            if (Updaterequest == null)
                throw new ArgumentNullException(nameof(Updaterequest));

            ValidationHelper.ValidateModel(Updaterequest);

            var existing = await _generalDepartmentRepository.GetByIdAsync(Updaterequest.Id);
            if (existing == null)
                return null;

            _mapper.Map(Updaterequest, existing);
            var updated = await _generalDepartmentRepository.UpdateAsync(existing);
            return _mapper.Map<GeneralDepartmentResponse>(updated);
        }
    }
}
