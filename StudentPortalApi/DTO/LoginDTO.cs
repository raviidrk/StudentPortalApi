using System.ComponentModel.DataAnnotations;

namespace StudentPortalApi.DTO
{
    public class LoginDTO
    {
        [Required]
        public string UserName { get; set; }
        [Required]
        public string Password { get; set; }

    }
}
