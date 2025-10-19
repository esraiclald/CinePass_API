using System.ComponentModel.DataAnnotations;

namespace CinePass_API.Models
{
    public class Halls
    {
        [Key]
        public int hall_ID1 { get; set; }
        public string name { get; set; }

        public virtual ICollection<Seats>? Seats { get; set; }
        public virtual ICollection<Showtimes>? Showtimes { get; set; }

    }
}
