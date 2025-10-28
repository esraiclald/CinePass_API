using CinePass_API.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CinePass_API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class HallController : ControllerBase
    {
        private readonly AppDbContext _context;

        public HallController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("GetHalls")]
        public IActionResult GetHalls()
        {
            var halls = _context.Halls.ToList();
            return Ok(halls);
        }
        [HttpGet("GetHallById/{id}")]
        public IActionResult GetHallById(int id)
        {
            var hall = _context.Halls.Find(id);
            if (hall == null)
            {
                return NotFound("Hall not found.");
            }
            return Ok(hall);
        }

        [HttpPost("AddHall")]
        [Authorize(Roles = "Admin")]
        public IActionResult AddHall([FromBody] Models.Halls hall)
        {
            if (hall == null)
            {
                return BadRequest("Seat data is null.");
            }
            _context.Halls.Add(hall);
            _context.SaveChanges();
            return CreatedAtAction(nameof(GetHalls), new { id = hall.hall_ID1 }, hall);
        }

        [HttpDelete("DeleteHall/{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult DeleteHall(int id)
        {
            var hall = _context.Halls.Find(id);
            if (hall == null)
            {
                return NotFound("Hall not found.");
            }
            _context.Halls.Remove(hall);
            _context.SaveChanges();
            return NoContent();
        }

        [HttpPut("UpdateHall/{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult UpdateHall(int id, [FromBody] Models.Halls updatedHall)
        {
            if (updatedHall == null || updatedHall.hall_ID1 != id)
            {
                return BadRequest("Invalid hall data.");
            }
            var existingHall = _context.Halls.Find(id);
            if (existingHall == null)
            {
                return NotFound("hall not found.");
            }
            existingHall.name = updatedHall.name;
            existingHall.hall_ID1 = updatedHall.hall_ID1;
            _context.Halls.Update(existingHall);
            _context.SaveChanges();
            return NoContent();
        }
    }
}
