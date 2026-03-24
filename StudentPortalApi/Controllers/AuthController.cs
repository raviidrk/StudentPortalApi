using Azure.Core;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentPortalApi.Context;
using StudentPortalApi.DTO;
using StudentPortalApi.PasswordEncrypter;
using StudentPortalApi.TokenService;
using System.Security.Cryptography;

namespace StudentPortalApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly JwtService _jwtService;

        public AuthController(ApplicationDbContext context, JwtService jwtService)
        {
            _context = context;
            _jwtService = jwtService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDTO request)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.UserName == request.UserName);

            if (user == null)
                return Unauthorized("Invalid username or password");

            var isValid = PasswordHelper.VerifyPassword(
                request.Password,
                user.PasswordHash,
                user.PasswordSalt);

            if (!isValid)
                return Unauthorized("Invalid username or password");

            //  Update login time
            user.LoginTime = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            var token = _jwtService.GenerateToken(user);
            var refreshToken = GenerateRefreshToken();

            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7); // refresh token valid for 7 days
            return Ok(new
            {
                AccessToken = token,
                RefreshToken = refreshToken,
                Role = user.Role.ToString()
            });
        }

        [Authorize]
        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            var userId = User.FindFirst("UserId")?.Value;

            var user = await _context.Users.FindAsync(Guid.Parse(userId));

            if (user == null)
                return NotFound();

            //  Update logout time
            user.LogoutTime = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok("Logged out successfully");
        }

        public static string GenerateRefreshToken()
        {
            var randomBytes = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomBytes);

            return Convert.ToBase64String(randomBytes);
        }

        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken(TokenRequestDto request)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.RefreshToken == request.RefreshToken);

            if (user == null)
                return Unauthorized("Invalid refresh token");

            if (user.RefreshTokenExpiryTime < DateTime.UtcNow)
                return Unauthorized("Refresh token expired");

            // 🔄 Generate new access token
            var newAccessToken = _jwtService.GenerateToken(user);

            return Ok(new
            {
                AccessToken = newAccessToken
            });
        }
    }
}
