namespace CinePass_API.Models
{
    public class UpdateUserDTO
    {
        public Guid userGUID { get; set; }
        public string name { get; set; }
        public string surname { get; set; }
        public string email { get; set; }
        public int genderID { get; set; }
        public string phoneNumber { get; set; }
        public DateOnly dateOfBirth { get; set; }
        public DateOnly createdAt { get; set; }
        public int roleID { get; set; }
    }
}
