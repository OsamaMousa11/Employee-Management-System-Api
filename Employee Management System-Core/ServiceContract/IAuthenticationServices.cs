using Employee_Management_System_Core.Domain.IdentityEntites;
using Employee_Management_System_Core.DTO;
using Employee_Management_System_Core.DTO.AuthenticationDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Management_System_Core.ServiceContract
{
    public  interface IAuthenticationServices
    {

        // ====== Authentication ======
        Task<AuthenticationResponse> RegisterAsync(RegisterDTO registerDTO);
        Task<AuthenticationResponse> LoginAsync(LoginDTO loginDTO);
        Task<AuthenticationResponse> RefreshTokenAsync(string token);
        Task<bool> RevokeTokenAsync(string token);

        // ====== Roles ======
        Task<string> AddRoleToUserAsync(AddRoleDTO model);
        Task<IEnumerable<ApplicationRole>> GetAllRolesAsync();
        Task<string> DeleteRoleAsync(string roleName);

        // ====== Users ======
        Task<IEnumerable<ApplicationUser>> GetAllUsersAsync();
        Task<ApplicationUser?> GetUserByIdAsync(string id);
        Task<string> UpdateUserAsync(UpdateUserDTO dto);
        Task<string> DeleteUserAsync(string id);
    }
}
