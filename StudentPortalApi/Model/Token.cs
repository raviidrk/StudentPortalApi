using System.ComponentModel.DataAnnotations;

namespace StudentPortalApi.Model
{
    public class Token
    {
        [Key]
        public int Id { get; set; }
        public int UserId { get; set; }
        public string RefereshToken { get; set; }
        public DateTime RefreshTokenExpiryTime { get; set; }
        public bool Isrevoked { get; set; }
        public User User { get; set; }
    }
}
