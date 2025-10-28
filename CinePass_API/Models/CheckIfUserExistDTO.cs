using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinePassAPI.Models
{
    public class CheckIfUserExistDTO
    {
        public string? email { get; set; }
        public string? phoneNumber { get; set; }
    }
}
