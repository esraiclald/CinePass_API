using CinePass_API.Data;
using CinePass_API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CinePass_API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class GenreController : ControllerBase
    {

        private readonly AppDbContext appDbContext;

        public GenreController(AppDbContext context)
        {
            appDbContext = context;
        }

        [HttpGet("getGenres")]
        public IActionResult GetGenres()
        {
            var genres = appDbContext.Genres.ToList();
            return Ok(genres);
        }

        [HttpGet("getGenreById/{id}")]
        public IActionResult GetGenreById(int id)
        {
            var genre = appDbContext.Genres.FirstOrDefault(g => g.genreID == id);
            if (genre == null)
            {
                return NotFound();
            }
            return Ok(genre);
        }

        [HttpPost("addGenre")]
        [Authorize(Roles = "Admin")]
        public IActionResult AddGenre([FromBody] Genres genre)
        {
            if (genre == null)
            {
                return BadRequest("Invalid genre data.");
            }
            appDbContext.Genres.Add(genre);
            appDbContext.SaveChanges();
            return CreatedAtAction(nameof(GetGenreById), new { id = genre.genreID }, genre);
        }  
        
        [HttpPut("updateGenre/{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult UpdateGenre(int id, [FromBody] Genres updatedGenre)
        {
            if (updatedGenre == null || updatedGenre.genreID != id)
            {
                return BadRequest("Invalid genre data.");
            }
            var existingGenre = appDbContext.Genres.Find(id);
            if (existingGenre == null)
            {
                return NotFound();
            }
            existingGenre.name = updatedGenre.name;
            appDbContext.SaveChanges();
            return NoContent();
        }

        [HttpDelete("deleteGenre/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteGenre(int id)
        {
            var genre = appDbContext.Genres.Find(id);
            if (genre == null)
            {
                return NotFound();
            }
            appDbContext.Genres.Remove(genre);
            await appDbContext.SaveChangesAsync();
            return NoContent();
        }
    }
}
