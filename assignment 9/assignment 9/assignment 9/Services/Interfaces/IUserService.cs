using assignment_9.Models;
using assignment_9.DTOs;

namespace assignment_9.Services.Interfaces
{
    public interface IUserService
    {
        
        Task<bool> CreateUser(RegisterRequest newUser);

        Task<List<User>> GetAll();

        
        Task<string> Login(LoginRequest user);

        string GenerateToken(User user);
    }
}
