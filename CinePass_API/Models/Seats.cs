using System.ComponentModel.DataAnnotations;

namespace CinePass_API.Models
{
    public class Seats
    {
        [Key]
        public int seatID { get; set; }
        public string? row { get; set; }
        public int hall_ID1 { get; set; }
        public Halls? Hall { get; set; }

        public virtual ICollection<Tickets>? Tickets { get; set; }
    }
}
