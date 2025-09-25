using AnimeManagerApi.Data;
using AnimeManagerApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AnimeManagerApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudiosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public StudiosController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Studios
        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetStudios()
        {
            var studios = await _context.Studios
                                        .Select(s => new
                                        {
                                            s.Id,
                                            s.Nombre
                                        })
                                        .ToListAsync();

            return Ok(studios);
        }

        // GET: api/Studios/5
        [HttpGet("{id}")]
        public async Task<ActionResult<object>> GetStudio(int id)
        {
            var studio = await _context.Studios
                                       .Where(s => s.Id == id)
                                       .Select(s => new
                                       {
                                           s.Id,
                                           s.Nombre
                                       })
                                       .FirstOrDefaultAsync();

            if (studio == null)
                return NotFound();

            return Ok(studio);
        }

        // POST: api/Studios
        [HttpPost]
        public async Task<ActionResult<object>> PostStudio([FromBody] Studio studio)
        {
            _context.Studios.Add(studio);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetStudio), new { id = studio.Id }, new { studio.Id, studio.Nombre });
        }

        // PUT: api/Studios/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutStudio(int id, [FromBody] Studio studio)
        {
            if (id != studio.Id)
                return BadRequest();

            _context.Entry(studio).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Studios.Any(e => e.Id == id))
                    return NotFound();
                else
                    throw;
            }

            return NoContent();
        }

        // DELETE: api/Studios/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudio(int id)
        {
            var studio = await _context.Studios.FindAsync(id);
            if (studio == null)
                return NotFound();

            _context.Studios.Remove(studio);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}