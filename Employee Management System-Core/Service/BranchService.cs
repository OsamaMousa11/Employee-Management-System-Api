using AutoMapper;
using Employee_Management_System_Core.Domain.Entites;
using Employee_Management_System_Core.Domain.IRepositoryContract;
using Employee_Management_System_Core.DTO.BranchsDto;
using Employee_Management_System_Core.DTO.BranchsDTO;

using Employee_Management_System_Core.Helper;
using Employee_Management_System_Core.ServiceContract;
using Org.BouncyCastle.Asn1.Ocsp;

namespace Employee_Management_System_Core.Service
{
     public class BranchService : IBranchService
    {
        private readonly IBranchRepository _branchRepository;
        private readonly IMapper _mapper;
        public BranchService(IBranchRepository branchRepository , IMapper mapper)
        {
         _branchRepository = branchRepository;
            _mapper = mapper;

        }

        public async Task<BranchResponse> CreateBranchAsync(BranchAddRequest request)
        {
            if (request == null)
                throw new ArgumentNullException(nameof(request));

            ValidationHelper.ValidateModel(request);

            var branchEntity =   _mapper.Map<Branch>(request);
            branchEntity.Id = Guid.NewGuid();
            var  CreatedBranch= await _branchRepository.CreateAsync(branchEntity);
            return _mapper.Map<BranchResponse>(CreatedBranch);
        }
            

        public async Task <bool> DeleteBranchAsync(Guid id)
        {  
            if(id== Guid.Empty)
                throw new ArgumentNullException(nameof(id));

            var branch = await _branchRepository.GetByIdAsync(id);
            if (branch == null)
                return false;

            await _branchRepository.DeleteAsync(branch);
            return true;

        }

        public  async  Task<List<BranchResponse>> GetAllBranchesAsync()
        {
           var Branches=await  _branchRepository.GetAllAsync();
            if(Branches.Count==0)
                return new List<BranchResponse>();
            return _mapper.Map<List<BranchResponse>>(Branches);
        }

        public async  Task<BranchResponse?> GetBranchByIdAsync(Guid id)
        {
            if(id== Guid.Empty)
                throw new ArgumentNullException(nameof(id));
            var branch= await _branchRepository.GetByIdAsync(id);
            if(branch==null) 
                return null;
            return _mapper.Map<BranchResponse>(branch);

        }

        public  async  Task<BranchResponse?> GetByNameAsync(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Branch name cannot be null or empty.", nameof(name));
            var branch= await _branchRepository.GetByNameAsync(name);
            if(branch==null)
                return null;
            return _mapper.Map<BranchResponse>(branch);
        }

        public async Task<BranchResponse> UpdateBranchAsync(BranchUpdateRequest Updaterequest)
        {
            if(Updaterequest==null)
                throw new ArgumentNullException(nameof(Updaterequest));

            ValidationHelper.ValidateModel(Updaterequest);

            var existingBranch = await _branchRepository.GetByIdAsync(Updaterequest.Id);
            if (existingBranch == null)
                return null;

            _mapper.Map(Updaterequest, existingBranch);
            var updatedBranch= await _branchRepository.UpdateAsync(existingBranch);
            return _mapper.Map<BranchResponse>(updatedBranch);
        }
    }
}
