namespace CinePass_API.Models
{
    public class PurchaseTicketRequest
    {
        public Guid userGUID { get; set; }
        public int showtimeID { get; set; }
        public List<int> seatIDs { get; set; } = new List<int>();
    }
}
