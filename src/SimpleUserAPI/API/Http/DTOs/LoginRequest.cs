using System.ComponentModel.DataAnnotations;
using SimpleUserAPI.Domain;

namespace SimpleUserAPI.API.Http.DTOs
{
    public class LoginRequest
    {
        [Required]
        public string Email { get; set; } = string.Empty;
        [Required]
        public string Password { get; set; } = string.Empty;

        public User ToDomain()
        {
            return new User
            {
                Email = this.Email,
                RawPassword = this.Password,
            };
        }
    }
}