using System.ComponentModel.DataAnnotations;

namespace CinePass_API.Models
{
    public class Genders
    {
        [Key]
        public int genderID { get; set; }
        public string gender { get; set; }
        public virtual ICollection<Users>? Users { get; set; }
    }
}
