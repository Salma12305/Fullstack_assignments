using assignment_10.DTOs;
using assignment_10.Models;

namespace assignment_10.Repositories.Interfaces
{
    public interface IUserRepository
    {
        Task<User> CreateUser(User newUser);
        Task<List<User>> GetAll();
        Task<bool> EmailExists(string email);
        Task<User> Login(LoginRequest user);
    }
}
