using Microsoft.AspNetCore.Identity;

namespace EcoRAEEUAC.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string NombreCompleto { get; set; } = string.Empty;
    }
}
