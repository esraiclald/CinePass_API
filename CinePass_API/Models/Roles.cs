using System.ComponentModel.DataAnnotations;

namespace CinePass_API.Models
{
    public class Roles
    {
        [Key]
        public int roleID { get; set; }
        public string role { get; set; }

        public virtual ICollection<Users>? Users { get; set; }
    }
}
