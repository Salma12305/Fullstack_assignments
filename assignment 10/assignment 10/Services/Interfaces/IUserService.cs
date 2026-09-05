using assignment_10.DTOs;
using assignment_10.Models;

namespace assignment_10.Services.Interfaces
{
    public interface IUserService
    {

        Task<bool> CreateUser(RegisterRequest newUser);

        Task<List<User>> GetAll();


        Task<string> Login(LoginRequest user);

        string GenerateToken(User user);
    }
}
