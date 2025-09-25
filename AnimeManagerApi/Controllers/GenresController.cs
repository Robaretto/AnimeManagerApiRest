using AnimeManagerApi.Data;
using AnimeManagerApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AnimeManagerApi.Controllers
{
    [Route("api/[controller]")]       // 👉 La ruta será /api/Genres
    [ApiController]                   // 👉 Indica que este controlador es API
    public class GenresController : ControllerBase
    {
        private readonly AppDbContext _context;

        // 👉 Inyectamos el contexto de la BD
        public GenresController(AppDbContext context)
        {
            _context = context;
        }

        // ==========================
        // GET: api/Genres
        // 👉 Devuelve todos los géneros
        // ==========================
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Genre>>> GetGenres()
        {
            return await _context.Genres.ToListAsync();
        }

        // ==========================
        // GET: api/Genres/5
        // 👉 Devuelve un género por ID
        // ==========================
        [HttpGet("{id}")]
        public async Task<ActionResult<Genre>> GetGenre(int id)
        {
            var genre = await _context.Genres.FindAsync(id);

            if (genre == null)
            {
                return NotFound();
            }

            return genre;
        }

        // ==========================
        // POST: api/Genres
        // 👉 Crea un nuevo género
        // ==========================
        [HttpPost]
        public async Task<ActionResult<Genre>> PostGenre(Genre genre)
        {
            _context.Genres.Add(genre);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetGenre), new { id = genre.Id }, genre);
        }

        // ==========================
        // PUT: api/Genres/5
        // 👉 Actualiza un género existente
        // ==========================
        [HttpPut("{id}")]
        public async Task<IActionResult> PutGenre(int id, Genre genre)
        {
            if (id != genre.Id)
            {
                return BadRequest();
            }

            _context.Entry(genre).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Genres.Any(e => e.Id == id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // ==========================
        // DELETE: api/Genres/5
        // 👉 Elimina un género por ID
        // ==========================
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteGenre(int id)
        {
            var genre = await _context.Genres.FindAsync(id);
            if (genre == null)
            {
                return NotFound();
            }

            _context.Genres.Remove(genre);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
