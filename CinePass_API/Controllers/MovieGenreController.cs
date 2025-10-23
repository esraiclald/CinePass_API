using Microsoft.AspNetCore.Mvc;
using CinePass_API.Data;
using Microsoft.EntityFrameworkCore;
using CinePass_API.Models;
using Microsoft.AspNetCore.Authorization;

namespace CinePass_API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class MovieGenreController : ControllerBase
    {
        private readonly AppDbContext _context;

        public MovieGenreController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("GetMovieGenres")]
        public IActionResult GetMovieGenres()
        {
            var movieGenres = _context.MovieGenre
                              .Include(mg => mg.Movie).Include(mg => mg.Genre)
                              .Select(mg => new
                              {
                                MovieTitle = mg.Movie.title,
                                GenreName = mg.Genre.name
                              }).ToList();
            return Ok(movieGenres);
        }

        [HttpGet("GetGenresByMovieId/{id}")]
        public IActionResult GetGenresByMovieId(int id)
        {
            var genres = _context.MovieGenre.Where(mg => mg.movieID == id)
                            .Include(mg => mg.Genre).Include(mg => mg.Movie)
                            .Select(mg => new
                            {
                                MovieTitle = mg.Movie.title,
                                GenreName = mg.Genre.name
                            }).ToList(); 
            return Ok(genres);
        }

        [HttpGet("GetTop2GenresByMovie/{id}")]
        public IActionResult GetTop2GenresByMovie(int id)
        {
            var genres = _context.MovieGenre.Where(mg => mg.movieID == id)
                            .Include(mg => mg.Genre).Include(mg => mg.Movie)
                            .Select(mg => new
                            {
                                MovieTitle = mg.Movie.title,
                                GenreName = mg.Genre.name
                            }).Take(2).ToList();
            return Ok(genres);
        }

        [HttpGet("GetMoviesByGenreId/{id}")]
        public async Task<IActionResult> GetMoviesByGenreId(int id)
        {
            var movies = _context.MovieGenre.Where(mg => mg.genreID == id)
                            .Include(mg => mg.Genre).Include(mg => mg.Movie)
                            .Select(mg => new
                            {
                                MovieTitle = mg.Movie.title,
                                MovieDescrp = mg.Movie.description, 

                                GenreName = mg.Genre.name
                            }).ToList();
            return Ok(movies);
        }

        [HttpPost("PostMovieGenres")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> PostMovieGenres([FromBody] MovieGenres movieGenre)
        {
            if (movieGenre == null) return BadRequest();
            _context.MovieGenre.Add(movieGenre);
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpPut("UpdateMovieGenresByMovie/{movieId}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateMovieGenres(int movieId, [FromBody] List<int> updatedMovieGenreIds)
        {
            var existingMovieGenres = _context.MovieGenre.Where(mg => mg.movieID == movieId).ToList();
            var existingGenreIds = existingMovieGenres.Select(g => g.genreID).ToList();

            var genresToRemove = existingMovieGenres.Where(mg => !updatedMovieGenreIds.Contains(mg.genreID)).ToList();
            _context.RemoveRange(genresToRemove);

            var genresToAdd = updatedMovieGenreIds.Where(id => !existingGenreIds.Contains(id))
                                                   .Select(id => new MovieGenres {movieID=movieId, genreID=id });
            await _context.AddRangeAsync(genresToAdd);
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpDelete("DeleteMovieGenreByMovie/{movieId}/{genreId}")]
        [Authorize(Roles="Admin")]
        public async Task<IActionResult> DeleteMovieGenre(int movieId, int genreId)
        {
            var movieGenre = await _context.MovieGenre.FirstOrDefaultAsync(mg => mg.genreID == genreId && mg.movieID == movieId);

            if (movieGenre == null) return NotFound();

            _context.MovieGenre.Remove(movieGenre);
            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}
