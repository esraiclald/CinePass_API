using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinePassAPI.Models
{
    public class TempUser
    {
        public string? email { get; set; }
        public string? phoneNumber { get; set; }
        public string? name { get; set; }
        public string? surname { get; set; }
        public int genderId { get; set; }
        public DateOnly dateOfBirth { get; set; }
        public string password { get; set; }
    }
}
