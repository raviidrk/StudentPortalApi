using System.ComponentModel.DataAnnotations;

namespace StudentPortalApi.Model
{

    public class User
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [MaxLength(50)]
        public string FullName { get; set; }
        [Required]
        [MaxLength(50)]
        public string UserName { get; set; }

        public string PasswordHash { get; set; }

        public string PasswordSalt { get; set; }

        [Required]
        public string Role { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        [MaxLength(15)]
        public string? PhoneNumber { get; set; }
        public Guid? ReferenceId { get; set; }

        public DateTime? LoginTime { get; set; } = DateTime.UtcNow;

        public DateTime? LogoutTime { get; set; }
        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiryTime { get; set; }
    }
}
