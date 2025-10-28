using CinePass_API.Data;
using CinePass_API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CinePass_API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class MovieController : ControllerBase
    {
        private readonly AppDbContext _context;

        public MovieController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("getMovies")]
        public async Task<IActionResult> GetMovies()
        {
            var movies = await _context.Movies.ToListAsync();
            return Ok(movies);
        }

        [HttpGet("getMovieById/{id}")]
        public IActionResult GetMovieById(int id)
        {
            var movie = _context.Movies.FirstOrDefault(m => m.movieID == id);
            if (movie == null)
            {
                return NotFound();
            }
            return Ok(movie);
        }

        [HttpGet("GetNewReleases")]
        public async Task<IActionResult> GetNewReleases()
        {
            var oneMonthAgo = DateTime.Now.AddMonths(-1);
            var month= DateOnly.FromDateTime(oneMonthAgo);
            var newReleases = await _context.Movies
                .Where(m => m.createdAt >= month)
                .ToListAsync();
            return Ok(newReleases);
        }

        [HttpGet("SearchMovieByMovieName")]
        public async Task<ActionResult<IEnumerable<Movies>>> SearchMovieByMovieName([FromQuery] string? search)
        {
            var query = _context.Movies.AsQueryable();
            search = search.ToLower();
            if (string.IsNullOrWhiteSpace(search))
            {
                return BadRequest("Movie name parameter is required.");
            }
            query = query.Where(m => m.title.Contains(search));
            var movies = await query.ToListAsync();
            return Ok(movies);
        }

        [HttpPost("addMovie")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddMovie([FromBody] Movies movie)
        {
            if (movie == null)
            {
                return BadRequest("Invalid movie data.");
            }
            _context.Movies.Add(movie);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetMovieById), new { id = movie.movieID }, movie);
        }

        [HttpPut("updateMovie/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateMovie(int id, [FromBody] Movies updatedMovie)
        {
            if (updatedMovie == null || updatedMovie.movieID != id)
            {
                return BadRequest("Invalid movie data.");
            }
            var existingMovie = await _context.Movies.FindAsync(id);
            if (existingMovie == null)
            {
                return NotFound();
            }
            existingMovie.title = updatedMovie.title;
            existingMovie.description = updatedMovie.description;
            existingMovie.duration = updatedMovie.duration;
            existingMovie.createdAt = updatedMovie.createdAt;
            existingMovie.posterURL = updatedMovie.posterURL;
            _context.Movies.Update(existingMovie);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("deleteMovie/{id}")]
        [Authorize (Roles = "Admin")]
        public async Task<IActionResult> DeleteMovie(int id)
        {
            var movie = await _context.Movies.FindAsync(id);
            if (movie == null)
            {
                return NotFound();
            }
            _context.Movies.Remove(movie);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpGet("GetMovieCount")]
        public async Task<IActionResult> GetMovieCount()
        {
            var movieCount = await _context.Movies.CountAsync();
            return Ok(movieCount);
        }

    }
}
