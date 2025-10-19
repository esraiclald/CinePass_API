namespace CinePass_API.Models
{
    public class PurchaseTicketResponse
    {
        public List<Tickets> ticketsList { get; set; } = new List<Tickets>();
        public decimal totalPrice { get; set; }
        public string QR { get; set; }
    }
}
