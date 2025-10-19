using CinePass_API.Data;
using CinePass_API.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;


namespace CinePass_API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly AppDbContext _context;

        public AuthController(IConfiguration configuration, AppDbContext context)
        {
            _configuration = configuration;
            _context = context;
        }
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            var user = _context.Users.Include(u => u.role)
               .FirstOrDefault(u => u.email.ToLower() == request.email.ToLower());

            if (user == null)
                return Unauthorized("Wrong e-mail or password!");

            var hasher = new PasswordHasher<Users>();
            var verificationResult = hasher.VerifyHashedPassword(user, user.passwordHash, request.password);

            if (verificationResult == PasswordVerificationResult.Failed)
                return Unauthorized("Wrong e-mail or password!");

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
                var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.userGUID.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.email),
                new Claim(ClaimTypes.Role, user.role.role)
                };
                var token = new JwtSecurityToken(
                                                issuer: _configuration["Jwt:Issuer"],
                                                audience: _configuration["Jwt:Audience"],
                                                claims: claims,
                                                expires: DateTime.Now.AddHours(1),
                                                signingCredentials: creds
                                                );

                return Ok(new
                {
                    token = new JwtSecurityTokenHandler().WriteToken(token),
                    user.userGUID,
                    user.email,
                    user.role.role
                });
          
        }
    }
}
