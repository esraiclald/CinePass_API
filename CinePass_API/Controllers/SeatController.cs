using CinePass_API.Data;
using CinePass_API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static Azure.Core.HttpHeader;

namespace CinePass_API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class SeatController : ControllerBase
    {
      private readonly AppDbContext _context;

        public SeatController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet ("GetSeats")]
        public async Task<IActionResult> GetSeats()
        {
            var seats = await _context.Seats.ToListAsync();
            return Ok(seats);
        }

        [HttpPost("AddSeat")]
        [Authorize(Roles = "Admin")]
        public async Task <IActionResult> AddSeat([FromBody] Models.Seats seat)
        {
            if (seat == null)
            {
                return BadRequest("Seat data is null.");
            }
            await _context.Seats.AddAsync(seat);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetSeats), new { id = seat.seatID }, seat);
        }

        [HttpDelete("DeleteSeat/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteSeat(int id)
        {
            var seat = await _context.Seats.FindAsync(id);
            if (seat == null)
            {
                return NotFound("Seat not found.");
            }
             _context.Seats.Remove(seat);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpPut ("UpdateSeat/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateSeat(int id, [FromBody] Models.Seats updatedSeat)
        {
            if (updatedSeat == null || updatedSeat.seatID != id)
            {
                return BadRequest("Invalid seat data.");
            }
            var existingSeat = await _context.Seats.FindAsync(id);
            if (existingSeat == null)
            {
                return NotFound("Seat not found.");
            }
            existingSeat.row = updatedSeat.row;
            existingSeat.hall_ID1 = updatedSeat.hall_ID1;
            _context.Seats.Update(existingSeat);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpGet("GetRowLetters")]
        public async Task<IActionResult> GetRowLetters()
        {
            var rowLetters = await _context.Seats
                .Select(s => s.row)
                .Distinct()
                .ToListAsync();
            return Ok(rowLetters);
        }

        [HttpGet("GetSeatsByHallId/{hallId}")]
        public async Task<IActionResult> GetSeatsByHallId(int hallId)
        {
            var seats = await _context.Seats
                .Where(s => s.hall_ID1 == hallId)
                .ToListAsync();
            if (seats == null || seats.Count == 0)
            {
                return NotFound("No seats found for the specified hall ID.");
            }
            return Ok(seats);
        }

        [HttpGet("GetEmptySeats/{showtimeID}")]
        public async Task<IActionResult> GetAvailableSeats(int showtimeID)
        {
            var seats = await _context.Seats.Include(s => s.Hall)
                .Include(s => s.Tickets).Where(s => s.Tickets == null ||  !s.Tickets.Any(t => t.showtimeID == showtimeID)).Select(s => new
                {
                    s.seatID,
                    s.hall_ID1,
                    s.row
                }).ToListAsync(); 
           

            return Ok(seats);
        }

        [HttpGet("GetAllSeatsByShowtimeId/{showtimeID}")]
        public async Task<IActionResult> GetAllSeatsByShowtimeId(int showtimeID)
        {
            var showtime = await _context.Showtimes.Include(s => s.Hall).FirstOrDefaultAsync(st => st.showtimeID == showtimeID);
            if (showtime == null) return NotFound("Showtime not found");
            var hallID = showtime.hall_ID1;
            var seats = await _context.Seats.Include(s => s.Hall).Include(s => s.Tickets).Select(s => new
            {
                s.seatID,
                s.hall_ID1,
                s.row,
                IsBooked = s.Tickets.Any(t => t.showtimeID == showtimeID)
            }).ToListAsync();

            return Ok(seats);
        }
    }
}
