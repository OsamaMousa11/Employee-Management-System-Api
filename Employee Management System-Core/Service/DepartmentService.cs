using AutoMapper;
using Employee_Management_System_Core.Domain.Entites;
using Employee_Management_System_Core.Domain.IRepositoryContract;
using Employee_Management_System_Core.DTO.DepartmentDTO;
using Employee_Management_System_Core.DTO.GeneralDepartmentDTO;
using Employee_Management_System_Core.Helper;
using Employee_Management_System_Core.ServiceContract;


namespace Employee_Management_System_Core.Service
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IDepartmentRepository _departmentRepository;
        private readonly IMapper _mapper;
        public DepartmentService(IDepartmentRepository departmentRepository, IMapper mapper)
        {
            _mapper=mapper;
          _departmentRepository=departmentRepository;
        }

        public async Task<bool> CheckNameExistsAsync(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name cannot be null or empty.", nameof(name));

            return await _departmentRepository.ExistsAsync(x => x.name.ToLower() == name.ToLower());
        }

        public  async Task<DepartmentResponse> CreateDepartmentAsync(DepartmentAddRequest? request)
        {
            if (request == null)
                throw new ArgumentNullException(nameof(request));

            ValidationHelper.ValidateModel(request);

            var DepartmentEntity = _mapper.Map<Department>(request);
            DepartmentEntity.Id = Guid.NewGuid();
            var CreatedDepartment = await _departmentRepository.CreateAsync(DepartmentEntity);
            return _mapper.Map<DepartmentResponse>(CreatedDepartment);
        }

        public async  Task<bool> DeleteDepartmentAsync(Guid id)
        {
            if (id == Guid.Empty)
                throw new ArgumentNullException(nameof(id));

            var Department = await _departmentRepository.GetByIdAsync(id);
            if (Department == null)
                return false;

            await _departmentRepository.DeleteAsync(Department);
            return true;
        }

        public  async Task<List<DepartmentResponse>> GetAllDepartmentAsync()
        {
            var Departments = await _departmentRepository.GetAllAsync();
            if (Departments.Count == 0)
                return new List<DepartmentResponse>();
            return _mapper.Map<List<DepartmentResponse>>(Departments);
        }

        public async Task<DepartmentResponse?> GetDepartmentyIdAsync(Guid id)
        {
            if (id == Guid.Empty)
                throw new ArgumentNullException(nameof(id));
            var Departments = await _departmentRepository.GetByIdAsync(id);
            if (Departments == null)
                return null;
            return _mapper.Map<DepartmentResponse>(Departments);
        }

        public  async Task<DepartmentResponse> UpdateDepartmentAsync(DepartmentUpdateRequest? Updaterequest)
        {
            if (Updaterequest == null)
                throw new ArgumentNullException(nameof(Updaterequest));

            ValidationHelper.ValidateModel(Updaterequest);

            var existing = await _departmentRepository.GetByIdAsync(Updaterequest.Id);
            if (existing == null)
                return null;

            _mapper.Map(Updaterequest, existing);
            var updated = await _departmentRepository.UpdateAsync(existing);
            return _mapper.Map<DepartmentResponse>(updated);
        }
    }
}
