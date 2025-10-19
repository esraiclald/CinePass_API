namespace CinePass_API.Models
{
    public class MovieGenres
    {
        public int movieID { get; set; }         
        public Movies? Movie { get; set; }         

        public int genreID { get; set; }       
        public Genres? Genre { get; set; }        
    }

}
