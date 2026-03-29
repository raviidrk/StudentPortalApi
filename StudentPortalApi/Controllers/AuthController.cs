using Azure.Core;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentPortalApi.Context;
using StudentPortalApi.DTO;
using StudentPortalApi.Model;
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

            //  Generate tokens
            var accessToken = _jwtService.GenerateToken(user);
            var refreshToken = JwtService.GenerateRefreshToken();

            // OPTIONAL: Revoke old tokens (recommended)
            var existingTokens = await _context.RefreshToken
                .Where(t => t.UserId == user.Id && !t.Isrevoked)
                .ToListAsync();

            foreach (var t in existingTokens)
            {
                t.Isrevoked = true;
            }

            //  Save new refresh token
            var newToken = new Token
            {
                UserId = user.Id,
                RefereshToken = refreshToken,
                RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7),
                Isrevoked = false
            };

            await _context.RefreshToken.AddAsync(newToken);

            //  Save all changes 
            await _context.SaveChangesAsync();

            return Ok(new
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                Role = user.Role // no need ToString if already string
            });
        }

        [Authorize]
        [HttpPost("logout")]
        public async Task<IActionResult> Logout([FromBody] TokenRequestDto request)
        {
            if (string.IsNullOrEmpty(request.RefreshToken))
                return BadRequest("Refresh token is required");

            var storedToken = await _context.RefreshToken
                .FirstOrDefaultAsync(t => t.RefereshToken == request.RefreshToken);

            if (storedToken == null)
                return NotFound("Token not found");

            if (storedToken.Isrevoked)
                return BadRequest("Token already revoked");

            //  Revoke token
            storedToken.Isrevoked = true;

            //  Optional: update logout time
            var user = await _context.Users.FindAsync(storedToken.UserId);
            if (user != null)
            {
                user.LogoutTime = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();

            return Ok("Logged out successfully");
        }



        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken(TokenRequestDto request)
        {
            if (string.IsNullOrEmpty(request.RefreshToken))
                return BadRequest("Refresh token is required");

            //  Find token in Token table
            var storedToken = await _context.RefreshToken
                .Include(t => t.User)
                .FirstOrDefaultAsync(t => t.RefereshToken == request.RefreshToken);

            if (storedToken == null)
                return Unauthorized("Invalid refresh token");

            if (storedToken.Isrevoked)
                return Unauthorized("Token has been revoked");

            if (storedToken.RefreshTokenExpiryTime < DateTime.UtcNow)
                return Unauthorized("Refresh token expired");

            var user = storedToken.User;

            //  Generate new tokens
            var newAccessToken = _jwtService.GenerateToken(user);
            var newRefreshToken = JwtService.GenerateRefreshToken();

            //  Revoke old refresh token (rotation)
            storedToken.Isrevoked = true;

            //  Save new refresh token
            var newToken = new Token
            {
                UserId = user.Id,
                RefereshToken = newRefreshToken,
                RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7),
                Isrevoked = false
            };

            await _context.RefreshToken.AddAsync(newToken);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                AccessToken = newAccessToken,
                RefreshToken = newRefreshToken
            });
        }
    }
}
