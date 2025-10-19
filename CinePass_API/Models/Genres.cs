using System.ComponentModel.DataAnnotations;

namespace CinePass_API.Models
{
    public class Genres
    {
        [Key]
        public int genreID { get; set; }
        public string name { get; set; }
        public virtual ICollection<MovieGenres>? MovieGenres { get; set; }
    }
}
