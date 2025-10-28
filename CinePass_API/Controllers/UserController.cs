using CinePass_API.Data;
using CinePass_API.Models;
using CinePassAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CinePass_API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UserController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UserController(AppDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        // GET /UserControllers/getUsers
        [HttpGet("getUsers")]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _context.Users.Include(U => U.role).Include(u => u.gender).ToListAsync();
            return Ok(users);
        }

        [HttpGet("SearchUser")]
        public async Task<ActionResult<IEnumerable<Users>>> SearchUserByEmail([FromQuery] string? search)
        {
            var query = _context.Users.AsQueryable();
            search.ToLower();
            if (string.IsNullOrWhiteSpace(search))
            {
                return BadRequest("Email parameter is required.");
            }
            query = query.Where(u =>
                u.name.Contains(search) || u.email.Contains(search) || u.surname.Contains(search));
            var users = await query.ToListAsync();
            return Ok(users);
        }

        [HttpGet("getUserByGUID/{guid}")]
        public async Task<IActionResult> GetUserById(Guid guid)
        {
            var user = await _context.Users
                .Include(u => u.role).Include(u =>u.gender)
                .FirstOrDefaultAsync(u => u.userGUID == guid);

            if (user == null)
                return NotFound();

            return Ok(user);
        }

        [HttpPost("CheckIfUserExist")]
        public async Task<IActionResult> CheckIfUserExist([FromBody] CheckIfUserExistDTO user)
        {
            if(string.IsNullOrWhiteSpace(user.email) || string.IsNullOrWhiteSpace(user.phoneNumber))
            {
                return BadRequest("E-mail and phone number are required!");
            }

            var email = user.email.ToLower();
            var existingUser = await _context.Users.AnyAsync(u => u.email == email || u.phoneNumber == user.phoneNumber);
            if(existingUser) return Conflict("User with the same email or phone number already exists.");
            return Ok();
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] TempUser tempUser)
        {
            if (tempUser == null)
                return BadRequest("Invalid user data.");

            var email = tempUser.email.ToLower();
            if (await _context.Users.AnyAsync(u => u.email == email))
            {
                return Conflict("Email already in use.");
            }

            var user = new Users
            {
                userGUID = Guid.NewGuid(),
                name = tempUser.name,
                surname = tempUser.surname,
                email = tempUser.email,
                phoneNumber = tempUser.phoneNumber,
                genderID = tempUser.genderId,
                dateOfBirth = tempUser.dateOfBirth,
                createdAt = DateOnly.FromDateTime(DateTime.Now),
                roleID = 2 // default role
            };
            var hasher = new PasswordHasher<Users>();
            user.passwordHash = hasher.HashPassword(user, tempUser.password);

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var createdUser = await _context.Users.Include(u => u.role)
                                                   .Include(u => u.gender)
                                                   .FirstOrDefaultAsync(u => u.userGUID == user.userGUID);

            return CreatedAtAction(nameof(GetUserById), new { guid = user.userGUID }, createdUser);
        }

        [HttpDelete("deleteUser/{guid}")]
        public async Task<IActionResult> DeleteUser(Guid guid)
        {
            var user = await _context.Users.FindAsync(guid);
            if (user == null)
                return NotFound();
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpPut("updateUser/{guid}")]
        public async Task<IActionResult> UpdateUser(Guid guid, [FromBody] UpdateUserDTO updatedUser)
        {
            if (updatedUser == null || guid != updatedUser.userGUID)
                return BadRequest("Invalid user data.");
            var existingUser = await _context.Users.FindAsync(guid);
            if (existingUser == null)
                return NotFound();
            existingUser.name = updatedUser.name;
            existingUser.surname = updatedUser.surname;
            existingUser.email = updatedUser.email;
            existingUser.genderID = updatedUser.genderID;
            existingUser.phoneNumber = updatedUser.phoneNumber;
            existingUser.dateOfBirth = updatedUser.dateOfBirth;
            existingUser.createdAt = existingUser.createdAt;
            existingUser.roleID = updatedUser.roleID;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpPut("changePassword/{guid}")]
        [Authorize]
        public async Task<IActionResult> ChangePassword(Guid guid, [FromBody] UpdateUserPasswordRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.NewPassword) || string.IsNullOrWhiteSpace(request.OldPassword))
                return BadRequest("Invalid password data.");
            var user = await _context.Users.FindAsync(guid);
            if (user == null)
                return NotFound();
            var hasher = new PasswordHasher<Users>();
            var verificationResult = hasher.VerifyHashedPassword(user, user.passwordHash, request.OldPassword);
            if (verificationResult == PasswordVerificationResult.Failed)
                return Unauthorized("Old password is incorrect.");
            user.passwordHash = hasher.HashPassword(user, request.NewPassword);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
