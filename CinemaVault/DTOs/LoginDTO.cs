using System.ComponentModel.DataAnnotations;

namespace DTOs
{
    public class LoginDTO
    {
        [Required]
        public string Username { get; set; } = null;
        [Required]
        public string Password { get; set; } = null;
        public string Message { get; set; } = string.Empty;
        public LoginDTO() { }
    }
}
