using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using SimpleUserAPI.Domain;

namespace SimpleUserAPI.API.Http.DTOs
{
    public class SignupRequest
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        [Required]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\da-zA-Z]).{8,}$", 
            ErrorMessage = "Password must contain at least one uppercase, one lowercase, one number and one special character")]
        public string Password { get; set; } = string.Empty;
        [Required]
        [JsonPropertyName("role")]
        public string RoleType { get; set; } = Role.User.ToString();

        public User ToDomain()
        {
            return new User
            {
                Email = this.Email,
                RawPassword = this.Password,
                Role = Enum.Parse<Role>(this.RoleType)
            };
        }
    }
}