using AnimeManager.Models;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using static AnimeManager.Components.Pages.AnimeList;

namespace AnimeManager.Services
{
    public class AnimeService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly AuthService _authService;

        public AnimeService(IHttpClientFactory httpClientFactory, AuthService authService)
        {
            _httpClientFactory = httpClientFactory;
            _authService = authService;
        }

        // =======================================
        // 🔹 Métodos usados en las páginas Razor
        // =======================================

        // Obtener todos los animes
        public async Task<List<AnimeDto>> GetAllAsync()
        {
            var client = CreateAuthorizedClient();
            var response = await client.GetAsync("Animes");

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<List<AnimeDto>>();
                return result ?? new List<AnimeDto>();
            }

            return new List<AnimeDto>();
        }

        // Obtener un anime por ID
        public async Task<AnimeDto?> GetByIdAsync(int id)
        {
            var client = CreateAuthorizedClient();
            var response = await client.GetAsync($"Animes/{id}");

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<AnimeDto>();
            }

            return null;
        }

        // Crear un nuevo anime
        public async Task<bool> AddAsync(AnimeDto nuevoAnime)
        {
            var client = CreateAuthorizedClient();
            var response = await client.PostAsJsonAsync("Animes", nuevoAnime);

            return response.IsSuccessStatusCode;
        }

        // Actualizar un anime existente
        public async Task<bool> UpdateAsync(int id, AnimeDto anime)
        {
            var client = CreateAuthorizedClient();
            var response = await client.PutAsJsonAsync($"Animes/{id}", anime);

            return response.IsSuccessStatusCode;
        }

        // Eliminar un anime por ID
        public async Task<bool> DeleteAsync(int id)
        {
            var client = CreateAuthorizedClient();
            var response = await client.DeleteAsync($"Animes/{id}");

            return response.IsSuccessStatusCode;
        }

        // 🔹 Obtener lista de estudios
        public async Task<List<StudioDto>> GetStudiosAsync()
        {
            var client = CreateAuthorizedClient(); // 👈 usamos el mismo cliente autorizado
            var response = await client.GetAsync("Studios");

            if (!response.IsSuccessStatusCode)
                return new List<StudioDto>();

            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<StudioDto>>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<StudioDto>();
        }

        // =======================================
        // 🔹 Cliente con token JWT
        // =======================================
        private HttpClient CreateAuthorizedClient()
        {
            var client = _httpClientFactory.CreateClient("AnimeApi");

            var token = _authService.ObtenerToken();
            if (!string.IsNullOrEmpty(token))
            {
                client.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            }

            return client;
        }
    }
}