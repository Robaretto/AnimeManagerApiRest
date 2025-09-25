using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using AnimeManager.Models;

namespace AnimeManager.Services
{
    public class AuthService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private Usuario? usuarioLogueado;
        private string? token;

        public AuthService(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        // 🔹 Hace POST a la API con email y password, y guarda el token + datos del usuario
        public async Task<bool> LoginAsync(string email, string password)
        {
            var client = _httpClientFactory.CreateClient("AnimeApi");

            var loginData = new { Email = email, Password = password };
            var response = await client.PostAsJsonAsync("Auth/login", loginData);

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<LoginResponse>();

                if (result != null && !string.IsNullOrEmpty(result.Token))
                {
                    token = result.Token;

                    // 🔎 Decodificamos el JWT para sacar claims
                    var handler = new JwtSecurityTokenHandler();
                    var jwt = handler.ReadJwtToken(token);

                    var emailClaim = jwt.Claims.FirstOrDefault(c => c.Type == "email")?.Value ?? email;
                    var nombreClaim = jwt.Claims.FirstOrDefault(c => c.Type == "nombre")?.Value ?? "Usuario API";
                    var rolClaim = jwt.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role || c.Type == "role")?.Value ?? "Usuario";

                    usuarioLogueado = new Usuario
                    {
                        Id = 1, // ⚡ si la API devuelve el ID, podés mapearlo
                        Nombre = nombreClaim,
                        Email = emailClaim,
                        Imagen = "default.jpg",
                        Rol = rolClaim
                    };

                    return true;
                }
            }

            return false;
        }

        // 🔹 Obtener usuario actual
        public Usuario? ObtenerUsuarioLogueado() => usuarioLogueado;

        // 🔹 Obtener token (para usar en otros servicios)
        public string? ObtenerToken() => token;

        // 🔹 Cerrar sesión
        public void Logout()
        {
            usuarioLogueado = null;
            token = null;
        }

        // 🔹 REGISTRO
        public async Task<bool> RegisterAsync(object registerData)
        {
            var client = _httpClientFactory.CreateClient("AnimeApi");

            var response = await client.PostAsJsonAsync("Auth/register", registerData);

            return response.IsSuccessStatusCode;
        }
        // Modelo interno para mapear la respuesta de login
        private class LoginResponse
        {
            public string Token { get; set; } = string.Empty;
        }
    }
}