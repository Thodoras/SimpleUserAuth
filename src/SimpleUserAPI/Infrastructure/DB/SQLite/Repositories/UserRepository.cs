using Microsoft.EntityFrameworkCore;
using SimpleUserAPI.Application.Authentication.Interfaces;
using SimpleUserAPI.Domain;

namespace SimpleUserAPI.Infrastructure.DB.SQLite.Models
{
    public class UserRepository : IUserRepository
    {
        private readonly UserDBContext _context;

        public UserRepository(UserDBContext context)
        {
            _context = context;
        }

        public async Task<User> GetByEmailAsync(string email)
        {
            var userModel = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (userModel == null)
            {
                throw new KeyNotFoundException("User not found.");
            }

            return userModel.ToDomain();
        }

        public async Task AddUserAsync(User user)
        {
            var model = UserModel.FromDomain(user);
            _context.Users.Add(model);
            await _context.SaveChangesAsync(); 
        }
    }
}