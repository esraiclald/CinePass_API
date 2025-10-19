using System.ComponentModel.DataAnnotations;

namespace CinePass_API.Models
{
    public class Showtimes
    {
        [Key]
        public int showtimeID { get; set; }
        public DateTime startTime { get; set; }
        public decimal price { get; set; }
        // Foreign Keys
        public int movieID { get; set; }
        public Movies? Movie { get; set; }
        public int hall_ID1 { get; set; }
        public Halls? Hall { get; set; }
        public virtual ICollection<Tickets>? Tickets { get; set; }
        public virtual ICollection<Orders>? Orders { get; set; }
    }
}
