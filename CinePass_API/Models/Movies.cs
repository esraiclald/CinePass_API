using System.ComponentModel.DataAnnotations;

namespace CinePass_API.Models
{
    public class Movies
    {
        [Key]
        public int movieID { get; set; }
        public string title { get; set; }
        public string description { get; set; }
        public byte? duration { get; set; }
        public DateOnly createdAt { get; set; }
        public string posterURL { get; set; }

        public virtual ICollection<MovieGenres>? MovieGenres { get; set; }

        public virtual ICollection<Showtimes>? Showtimes { get; set; }

    }
}
