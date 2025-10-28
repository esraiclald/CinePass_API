using CinePass_API.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CinePass_API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class GenderController : ControllerBase
    {
            private readonly AppDbContext _context;
            public GenderController(AppDbContext context)
            {
                _context = context ?? throw new ArgumentNullException(nameof(context));
            }
            [HttpGet("getGenders")]
            public async Task<IActionResult> GetGenders()
            {
                var genders = await _context.Genders.ToListAsync();
                return Ok(genders);
            }
        }
}
