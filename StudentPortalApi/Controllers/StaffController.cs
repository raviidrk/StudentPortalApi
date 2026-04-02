using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentPortalApi.Context;
using StudentPortalApi.DTO;
using StudentPortalApi.Model;
using StudentPortalApi.PasswordEncrypter;

namespace StudentPortalApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class StaffController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        public StaffController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var users = await _context.Users
                .Select(u => new StaffResponseDto
                {
                    Id = u.Id,
                    FullName = u.FullName,
                    UserName = u.UserName,
                    Role = u.Role,
                    PhoneNumber = u.PhoneNumber
                }).ToListAsync();

            return Ok(users);
        }

        // ✅ GET BY ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
                return NotFound();

            return Ok(new StaffResponseDto
            {
                Id = user.Id,
                FullName = user.FullName,
                UserName = user.UserName,
                Role = user.Role,
                PhoneNumber = user.PhoneNumber
            });
        }

        //  CREATE
        [HttpPost]
        public async Task<IActionResult> Create(StaffResponseDto dto)
        {
            var (hash, salt) = PasswordHelper.CreatePassword(dto.Password);

            var user = new User
            {
                FullName = dto.FullName,
                UserName = dto.UserName,
                PasswordHash = hash,
                PasswordSalt = salt,
                Role = dto.Role,
                PhoneNumber = dto.PhoneNumber,
                CreatedAt = DateTime.UtcNow
            };

            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();

            return Ok(new { message = "User created successfully" });
        }

        //  UPDATE
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, StaffResponseDto dto)
        {
            if (id != dto.Id)
                return BadRequest();

            var user = await _context.Users.FindAsync(id);

            if (user == null)
                return NotFound();

            user.FullName = dto.FullName;
            user.Role = dto.Role;
            user.PhoneNumber = dto.PhoneNumber;
            user.UserName = dto.UserName;
            if (!string.IsNullOrEmpty(dto.Password))
            {
                var (hash, salt) = PasswordHelper.CreatePassword(dto.Password);
                user.PasswordHash = hash;
                user.PasswordSalt = salt;
            }
            user.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(new { message = "User updated successfully" });
        }

        //  DELETE
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
                return NotFound();

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return Ok(new { message = "User deleted successfully" });
        }
    }
}
