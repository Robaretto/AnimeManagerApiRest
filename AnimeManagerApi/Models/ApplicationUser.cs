using Microsoft.AspNetCore.Identity;

namespace AnimeManagerApi.Models
{
    // Hereda de IdentityUser para extender usuarios
    public class ApplicationUser : IdentityUser
    {
        // Ejemplo: campos extra personalizados
        public string? Nombre { get; set; }
        public string? Apellido { get; set; }
        public string? DNI { get; set; }
    }
}