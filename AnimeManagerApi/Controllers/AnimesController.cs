using AnimeManagerApi.Data;
using AnimeManagerApi.Dtos;
using AnimeManagerApi.Models;
using AnimeManagerApi.Services;
using Microsoft.AspNetCore.Authorization;  // 👈 necesario
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AnimeManagerApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AnimesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AnimesController(AppDbContext context)
        {
            _context = context;
        }

        // ==========================
        // GET: api/Animes
        // (público)
        // ==========================
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AnimeDto>>> GetAnimes()
        {
            var animes = await _context.Animes
                .Include(a => a.Studio)
                .Include(a => a.Genres)
                .ToListAsync();

            return animes.Select(a => new AnimeDto
            {
                Id = a.Id,
                Titulo = a.Titulo,
                StudioId = a.StudioId,
                StudioNombre = a.Studio != null ? a.Studio.Nombre : string.Empty,
                GenresIds = a.Genres.Select(g => g.Id).ToList(),
                Genres = a.Genres.Select(g => g.Nombre).ToList(),
                Imagen = a.Imagen
            }).ToList();
        }

        // ==========================
        // GET: api/Animes/{id}
        // (público)
        // ==========================
        [HttpGet("{id}")]
        public async Task<ActionResult<AnimeDto>> GetAnime(int id)
        {
            var anime = await _context.Animes
                .Include(a => a.Studio)
                .Include(a => a.Genres)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (anime == null)
                return NotFound();

            return new AnimeDto
            {
                Id = anime.Id,
                Titulo = anime.Titulo,
                StudioId = anime.StudioId,
                StudioNombre = anime.Studio?.Nombre ?? string.Empty,
                GenresIds = anime.Genres.Select(g => g.Id).ToList(),
                Genres = anime.Genres.Select(g => g.Nombre).ToList(),
                Imagen = anime.Imagen
            };
        }

        // ==========================
        // POST: api/Animes
        // (requiere login)
        // ==========================
        [Authorize]
        [HttpPost]
        public async Task<ActionResult<AnimeDto>> PostAnime(AnimeDto animeDto)
        {
            var studio = await _context.Studios.FindAsync(animeDto.StudioId);
            if (studio == null)
                return BadRequest("El estudio no existe.");

            var anime = new Anime
            {
                Titulo = animeDto.Titulo,
                StudioId = animeDto.StudioId,
                Imagen = animeDto.Imagen,
                Studio = studio
            };

            foreach (var genreId in animeDto.GenresIds)
            {
                var genre = await _context.Genres.FindAsync(genreId);
                if (genre != null) anime.Genres.Add(genre);
            }

            _context.Animes.Add(anime);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetAnime), new { id = anime.Id }, animeDto);
        }

        // ==========================
        // PUT: api/Animes/{id}
        // (requiere login)
        // ==========================
        [Authorize]
        [HttpPut("{id}")]
        public async Task<ActionResult<AnimeDto>> PutAnime(int id, AnimeDto animeDto)
        {
            var anime = await _context.Animes
                .Include(a => a.Genres)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (anime == null) return NotFound();

            anime.Titulo = animeDto.Titulo;
            anime.StudioId = animeDto.StudioId;
            anime.Imagen = animeDto.Imagen;

            anime.Genres.Clear();
            foreach (var genreId in animeDto.GenresIds)
            {
                var genre = await _context.Genres.FindAsync(genreId);
                if (genre != null) anime.Genres.Add(genre);
            }

            await _context.SaveChangesAsync();

            return Ok(animeDto);
        }

        // IMAGENES
        [HttpPost("upload-image")]
        public async Task<IActionResult> UploadImage(IFormFile file, [FromServices] ImageService imageService)
        {
            var url = await imageService.UploadImageAsync(file);

            if (string.IsNullOrEmpty(url))
                return BadRequest("No se pudo subir la imagen");

            return Ok(new { Url = url });
        }

        // ==========================
        // DELETE: api/Animes/{id}
        // (requiere login)
        // ==========================
        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAnime(int id)
        {
            var anime = await _context.Animes.FindAsync(id);
            if (anime == null) return NotFound();

            _context.Animes.Remove(anime);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}