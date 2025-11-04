using SimpleUserAPI.Domain;

namespace SimpleUserAPI.Application.Authentication.Interfaces
{
    public interface IUserRepository
    {
        Task<User> GetByEmailAsync(string email);
        Task AddUserAsync(User user);
    }
}