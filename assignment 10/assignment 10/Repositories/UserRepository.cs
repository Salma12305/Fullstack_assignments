using assignment_10.Data;
using assignment_10.DTOs;
using assignment_10.Models;
using assignment_10.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace assignment_10.Repositories
{
    public class UserRepository : IUserRepository
    {
        private AppDbContext _dbContext;

        public UserRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<User> CreateUser(User newUser)
        {
            _dbContext.Users.Add(newUser);
            await _dbContext.SaveChangesAsync();
            return newUser;
        }

        public async Task<List<User>> GetAll()
        {
            return await _dbContext.Users.ToListAsync();
        }

        public async Task<bool> EmailExists(string email)
        {
            return await _dbContext.Users.AnyAsync(u => u.Email == email);
        }

        public async Task<User> Login(LoginRequest user)
        {
            var userFound = await _dbContext.Users.FirstOrDefaultAsync(u => u.Email == user.Email);

            if (userFound is null || !BCrypt.Net.BCrypt.Verify(user.Password, userFound.PasswordHash))
                return null;

            return userFound;
        }
    }
}
