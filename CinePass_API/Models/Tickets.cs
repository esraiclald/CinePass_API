using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CinePass_API.Models
{
    public class Tickets
    {
        [Key]   
        public Guid ticketGUID { get; set; }
        public decimal totalPrice { get; set; }
        public DateTime purchaseDate { get; set; }
        public string QRCode { get; set; }

        // Foreign Keys
        [ForeignKey("Showtimes")]
        public int showtimeID { get; set; }
        public Showtimes? Showtime { get; set; }

        [ForeignKey("Seats")]
        public int seatID { get; set; }
        public Seats? Seat { get; set; }

        [ForeignKey("Users")]
        public Guid userGUID { get; set; }
        public Users? User { get; set; }
        [ForeignKey("Orders")]
        public int orderID { get; set; }
        public Orders? Orders { get; set; }

    }
}
