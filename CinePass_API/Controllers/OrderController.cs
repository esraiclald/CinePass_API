using CinePass_API.Data;
using CinePass_API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CinePass_API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class OrderController(AppDbContext _context) : ControllerBase
    {
        [HttpGet("GetOrders")]
        public async Task<IActionResult> GetOrders()
        {
            var orders = await _context.Orders.ToListAsync();
            return Ok(orders);
        }

        [HttpGet("GetOrderByUserGUID/{guid}")]
        public async Task<IActionResult> GetOrderByUserGUID(Guid guid)
        {
            var orders = await _context.Orders.Where(o => o.userGUID == guid).ToListAsync();
            if (orders.Count == 0)
            {
                return NotFound("No orders found for the given user GUID.");
            }
            return Ok(orders);
        }
    }
}
