using System.ComponentModel.DataAnnotations;

namespace CinePass_API.Models
{
    public class Users
    {
        [Key]
        public Guid userGUID { get; set; }
        public string name { get; set; }
        public string surname { get; set; }
        public string email { get; set; }
        public string passwordHash { get; set; }
        public int genderID { get; set; }
        public Genders? gender { get; set; }
        public string phoneNumber { get; set; }
        public DateOnly dateOfBirth { get; set; }
        public DateOnly createdAt { get; set; }
        public int roleID { get; set; }
        public Roles? role { get; set; }

        public virtual ICollection<Tickets>? Tickets { get; set; }
        public virtual ICollection<Orders>? Orders { get; set; }
    }
}
