using System.ComponentModel.DataAnnotations;

namespace SimpleUserAPI.Domain
{
    public class User
    {
        public Guid Id { get; set; } = Guid.Empty;
        public string Email { get; set; } = string.Empty;
        public string RawPassword { get; set; } = string.Empty;
        public string EncryptedPassword { get; set; } = string.Empty;
        public Role Role { get; set; }
    }
}