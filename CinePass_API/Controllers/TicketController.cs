using CinePass_API.Data;
using CinePass_API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QRCoder;
using System.Drawing;
using System.Drawing.Imaging;

namespace CinePass_API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TicketController(AppDbContext _context) : ControllerBase
    {
        [HttpGet("GetTickets")]
        public async Task<IActionResult> GetTickets()
        {
            var tickets = await _context.Tickets.ToListAsync();
            return Ok(tickets);
        }

        [HttpGet("GetTicketByuserGUID/{id}")]
        public async Task<IActionResult> GetTicketByGUID(Guid id)
        {
            var tickets = await _context.Tickets.Include(t =>t.Showtime).ThenInclude(s => s.Movie)
                .Include(t => t.Seat).ThenInclude(s => s.Hall)
                .Where(t => t.userGUID == id).ToListAsync();
            if (tickets.Count == 0)
            {
                return NotFound("No tickets found for the given user ID.");
            }
            return Ok(tickets);
        }
        //[Authorize(Roles = "User")]
        [HttpPost("PostTicket")]
        public async Task<IActionResult> PurchaseTicket([FromBody] PurchaseTicketRequest ticketRequest)
        {
            if (ticketRequest == null || ticketRequest.seatIDs == null || ticketRequest.showtimeID == null)
            {
                return BadRequest();
            }

            var showtime = await _context.Showtimes.FirstOrDefaultAsync(s => s.showtimeID == ticketRequest.showtimeID);
            if (showtime == null) return NotFound();

            //Secili seansta kullanicinin sectigi koltuklar dolu mu kontrolu 
            var doluKoltuklar = await _context.Tickets.Where(t => t.showtimeID == ticketRequest.showtimeID && ticketRequest.seatIDs.Contains(t.seatID)).
                                Select(t => t.seatID).ToListAsync();
            if (doluKoltuklar.Any()) return BadRequest(); //doluysa hata gonderiliyor

            //?? ticket olusturulmasi lazim 
            var order = new Orders
            {
                userGUID = ticketRequest.userGUID,
                showtimeID = ticketRequest.showtimeID,
                totalPrice = ticketRequest.seatIDs.Count * showtime.price,
                purchaseDate = DateTime.Now
            };

            await _context.Orders.AddAsync(order);
            await _context.SaveChangesAsync();

            var path = "C:\\Users\\iclal\\Desktop\\CinePass\\CinePass_API\\CinePass_API\\Data\\QRCodes";
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }

            foreach (var seatId in ticketRequest.seatIDs)
            {
                var seat = await _context.Seats.Include(s => s.Hall).FirstOrDefaultAsync(s => s.seatID == seatId);

                string qrCodeFileName = $"{ticketRequest.userGUID}_{showtime.showtimeID}_{seatId}.png";
                string filePath = Path.Combine(path, qrCodeFileName);

                var qrCodeText = string.Format("Customer: {0} \nShowtime: {1}\nHall: {2}\nSeat Number:{3}\n Row: {4}",
                                                ticketRequest.userGUID,
                                                showtime.startTime,
                                                seat.Hall.name,
                                                seatId,
                                                seat.row);

                // QRCoder kullanımı
                QRCodeGenerator qrGenerator = new QRCodeGenerator();
                QRCodeData qrCodeData = qrGenerator.CreateQrCode(qrCodeText, QRCodeGenerator.ECCLevel.Q);
                QRCoder.QRCode qrCode = new QRCoder.QRCode(qrCodeData);

                using (Bitmap qrBitmap = qrCode.GetGraphic(20))  // 20: piksel yoğunluğu
                {
                    qrBitmap.Save(filePath, ImageFormat.Png);
                }


                var ticket = new Tickets
                {
                    userGUID = ticketRequest.userGUID,
                    orderID = order.orderID,
                    seatID = seatId,
                    QRCode = filePath,
                    showtimeID = ticketRequest.showtimeID,
                    purchaseDate = DateTime.Now
                };

                await _context.Tickets.AddAsync(ticket);
            }

            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpDelete("DeleteTicketByTicketID/{id}")]
        public async Task<IActionResult> DeleteTicketByTicketID(Guid id)
        {
            var ticket = await _context.Tickets.FindAsync(id);
            if (ticket == null) return NotFound();
            _context.Tickets.Remove(ticket);
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpDelete("DeleteTicketsByuserGUID/{id}")]
        public async Task<IActionResult> DeleteTicketsByuserGUID(Guid id)
        {
            var tickets = await _context.Tickets.Where(t => t.userGUID == id).ToListAsync();
            if (tickets.Count == 0) return NotFound();
            _context.Tickets.RemoveRange(tickets);
            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}
