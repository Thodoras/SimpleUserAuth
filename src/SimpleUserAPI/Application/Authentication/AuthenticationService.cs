using System.Security.Claims;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using SimpleUserAPI.Application.Authentication.Interfaces;
using SimpleUserAPI.Domain;

namespace SimpleUserAPI.Application.Authentication
{
    public interface IAuthenticationService
    {
        Task SignUpAsync(User user);
        Task<string> LoginAsync(User user);
    }

    public class AuthenticationService : IAuthenticationService
    {
        private readonly IUserRepository _userRepository;
        private readonly JwtSettings _jwtSettings;
        private readonly ILogger<AuthenticationService> _logger;

        public AuthenticationService(
            IUserRepository userRepository,
            IOptions<JwtSettings> jwtOptions,
            ILogger<AuthenticationService> logger
        )
        {
            _userRepository = userRepository;
            _jwtSettings = jwtOptions.Value;
            _logger = logger;
        }

        public async Task SignUpAsync(User user)
        {
            user.EncryptedPassword = EncryptPassword(user.RawPassword);
            await _userRepository.AddUserAsync(user);
        }

        public async Task<string> LoginAsync(User user)
        {
            var existingUser = await _userRepository.GetByEmailAsync(user.Email);
            if (!VerifyPassword(user.RawPassword, existingUser.EncryptedPassword))
            {
                throw new UnauthorizedAccessException("Invalid credentials.");
            }

            var jwtToken = GenerateJwtToken(existingUser);
            return jwtToken;
        }

        private string EncryptPassword(string RawPassword)
        {
            return BCrypt.Net.BCrypt.EnhancedHashPassword(RawPassword, BCrypt.Net.HashType.SHA512);
        }

        private bool VerifyPassword(string RawPassword, string EncryptedPassword)
        {
            return BCrypt.Net.BCrypt.EnhancedVerify(RawPassword, EncryptedPassword, BCrypt.Net.HashType.SHA512);
        }

        private string GenerateJwtToken(User user)
        {
            var key = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(_jwtSettings.Key));

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256),
                Claims = new Dictionary<string, object>
                {
                    { "sub", user.Id.ToString() },
                    { ClaimTypes.Email, user.Email },
                    { ClaimTypes.Role, user.Role.ToString() }
                },
                Expires = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpiryInMinutes),
                Issuer = _jwtSettings.Issuer,
                Audience = _jwtSettings.Audience
            };
            var tokenHandler = new JsonWebTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return token;
        }
    }
}