namespace CinePass_API.Models
{
    public class TicketDTO
    {
        public Guid ticketGUID { get; set; }
        public Guid userGUID { get; set; }
        public string posterURL { get; set; }
        public string title { get; set; }
        public string QRCode { get; set; }
        public int seatID { get; set; }
        public DateTime showtime { get; set; }
        public decimal totalPrice { get; set; }

    }
}
