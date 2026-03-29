using Microsoft.EntityFrameworkCore;
using StudentPortalApi.Context;
using StudentPortalApi.Model;
using StudentPortalApi.PasswordEncrypter;
using StudentPortalApi.TokenService;

namespace StudentPortalApi.DataSeeding
{
    public static class DbSeeder
    {
        public static async Task SeedSuperAdminAsync(ApplicationDbContext context)
        {
            // Check if any user exists
            if (await context.Users.AnyAsync())
                return;

            // Create password hash + salt
            var (hash, salt) = PasswordHelper.CreatePassword("superadmin123");

            var superAdmin = new User
            {
             
                FullName = "Super Admin",
                UserName = "superadmin",


                PasswordHash = hash,
                PasswordSalt = salt,

                Role = "superadmin",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            await context.Users.AddAsync(superAdmin);
            await context.SaveChangesAsync();

            var refreshToken = JwtService.GenerateRefreshToken();

            var token = new Token
            {
                UserId = superAdmin.Id, // make sure Id is generated
                RefereshToken = refreshToken,
                RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7),
                Isrevoked = false
            };

            await context.RefreshToken.AddAsync(token);
            await context.SaveChangesAsync();
        }
    }
}
