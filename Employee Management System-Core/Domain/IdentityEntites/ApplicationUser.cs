
using Employee_Management_System_Core.DTO.AuthenticationDTO;
using Microsoft.AspNetCore.Identity;


namespace Employee_Management_System_Core.Domain.IdentityEntites
{
    public class ApplicationUser : IdentityUser<Guid>
    {
        public ICollection<RefreshToken>? RefreshTokens { get; set; }= new List<RefreshToken>();
    }
}
