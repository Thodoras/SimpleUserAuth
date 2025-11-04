using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using SimpleUserAPI.Domain;

namespace SimpleUserAPI.Infrastructure.DB.SQLite.Models
{
    [Index(nameof(Email), IsUnique = true)]
    public class UserModel
    {
        [Key]
        public Guid Id { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;

        public User ToDomain()
        {
            return new User
            {
                Id = this.Id,
                Email = this.Email,
                EncryptedPassword = this.Password,
                Role = Enum.Parse<Role>(this.Role)
            };
        }

        public static UserModel FromDomain(User user)
        {
            return new UserModel
            {
                Id = user.Id == Guid.Empty ? Guid.NewGuid() : user.Id,
                Email = user.Email,
                Password = user.EncryptedPassword,
                Role = user.Role.ToString()
            };
        }
    }
}