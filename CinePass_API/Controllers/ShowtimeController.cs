using CinePass_API.Data;
using CinePass_API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CinePass_API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ShowtimeController(AppDbContext _context) : ControllerBase
    {

        [HttpGet("GetShowtimes")]
        public async Task<IActionResult> GetShowtimes()
        {
            var showtimes = await _context.Showtimes.ToListAsync();
            return Ok(showtimes);
        }

        [HttpGet("GetShowtimeById/{id}")]
        public async Task<IActionResult> GetShowtimeById(int id)
        {
            var showtime = await _context.Showtimes.FindAsync(id);
            if (showtime == null)
            {
                return NotFound("Showtime not found.");
            }
            return Ok(showtime);
        }

        [HttpGet("GetShowtimeByMovieId/{id}")]
        public async Task<IActionResult> GetShowtimeByMovieId(int id)
        {
            var showtimes = await _context.Showtimes
                .Where(s => s.movieID == id)
                .ToListAsync();
            if (showtimes == null || showtimes.Count == 0)
            {
                return NotFound("No showtimes found for the specified movie ID.");
            }
            return Ok(showtimes);
        }

        [HttpPost("PostShowtime")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> PostShowtime([FromBody] Showtimes showtime)
        {
            if (showtime == null)
            {
                return BadRequest("Invalid showtime data.");
            }
            _context.Showtimes.Add(showtime);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetShowtimes), new { id = showtime.showtimeID }, showtime);
        }

        [HttpPut("UpdateShowtime/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateShowtime(int id, [FromBody] Showtimes updatedShowtime)
        {
            if (updatedShowtime == null || id != updatedShowtime.showtimeID)
            {
                return BadRequest("Invalid showtime data!");
            }
            var existingShowtime = await _context.Showtimes.FindAsync(id);
            if (existingShowtime == null)
            {
                return NotFound();
            }

            existingShowtime.hall_ID1 = updatedShowtime.hall_ID1;
            existingShowtime.startTime = updatedShowtime.startTime;
            existingShowtime.movieID = updatedShowtime.movieID;
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpDelete("DeleteShowtimeById/{id}")]
        [Authorize(Roles="Admin")]
        public async Task<IActionResult> DeleteShowtimeById(int id)
        {
            var showtime = await _context.Showtimes.FindAsync(id);

            if (showtime == null) return NotFound("Invalid data");
            _context.Showtimes.Remove(showtime);
            await _context.SaveChangesAsync();
            return Ok("Showtime deleted successfully.");
        }

    }
}
