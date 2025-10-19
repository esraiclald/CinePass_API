using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CinePass_API.Models
{
    public class Orders
    {
        [Key]
        public int orderID { get; set; }

        [ForeignKey("Users")]
        public Guid userGUID { get; set; }
        public Users? Users { get; set; }

        [ForeignKey("Showtimes")]
        public int showtimeID { get; set; }
        public Showtimes? Showtimes { get; set; }

        public decimal totalPrice { get; set; }
        public DateTime purchaseDate { get; set; }

        public virtual ICollection<Tickets>? Tickets { get; set; }
    }
}
