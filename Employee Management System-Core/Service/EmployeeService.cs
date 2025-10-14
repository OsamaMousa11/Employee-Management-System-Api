using AutoMapper;
using Employee_Management_System_Core.Domain.Entites;
using Employee_Management_System_Core.Domain.IRepositoryContract;
using Employee_Management_System_Core.DTO.EmployeeDTO;
using Employee_Management_System_Core.Helper;
using Employee_Management_System_Core.ServiceContract;


namespace Employee_Management_System_Core.Service
{
   
        public class EmployeeService : IEmployeeService
        {
            private readonly IEmployeeRepository _employeeRepository;
            private readonly IMapper _mapper;

            public EmployeeService(IEmployeeRepository employeeRepository, IMapper mapper)
            {
                _employeeRepository = employeeRepository;
                _mapper = mapper;
            }

            public async Task<EmployeeResponse> CreateEmployeeAsync(EmployeeAddRequest? request)
            {
                if (request == null)
                    throw new ArgumentNullException(nameof(request));

                ValidationHelper.ValidateModel(request);

                var employeeEntity = _mapper.Map<Employee>(request);
            employeeEntity.Id = Guid.NewGuid();
            var created = await _employeeRepository.CreateAsync(employeeEntity);
                return _mapper.Map<EmployeeResponse>(created);
            }

            public async Task<EmployeeResponse?> GetEmployeeByIdAsync(Guid id)
            {
                if (id == Guid.Empty)
                    throw new ArgumentNullException(nameof(id));

                var employee = await _employeeRepository.GetByIdAsync(id);
                if (employee == null)
                    return null;

                return _mapper.Map<EmployeeResponse>(employee);
            }

           

            public async Task<List<EmployeeResponse>> GetAllEmployeesAsync()
            {
                var employees = await _employeeRepository.GetAllAsync();
                if (employees.Count == 0)
                    return new List<EmployeeResponse>();

                return _mapper.Map<List<EmployeeResponse>>(employees);
            }

            public async Task<EmployeeResponse?> UpdateEmployeeAsync(EmployeeUpdateRequest? request)
            {
                if (request == null)
                    throw new ArgumentNullException(nameof(request));

                ValidationHelper.ValidateModel(request);

                var existing = await _employeeRepository.GetByIdAsync(request.Id);
                if (existing == null)
                    return null;

                _mapper.Map(request, existing);
                var updated = await _employeeRepository.UpdateAsync(existing);
                return _mapper.Map<EmployeeResponse>(updated);
            }

            public async Task<bool> DeleteEmployeeAsync(Guid id)
            {
                if (id == Guid.Empty)
                    throw new ArgumentNullException(nameof(id));

                var employee = await _employeeRepository.GetByIdAsync(id);
                if (employee == null)
                    return false;

                await _employeeRepository.DeleteAsync(employee);
                return true;
            }

        public async  Task<bool> CheckNameExistsAsync(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name cannot be null or empty.", nameof(name));

            return await _employeeRepository.ExistsAsync( x=> x.name.ToLower() == name.ToLower());
        }
    }
    }

