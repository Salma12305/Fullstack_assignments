using assignment_9.Models;
using assignment_9.DTOs;

namespace assignment_9.Repositories.Interfaces
{
    public interface IUserRepository
    {
        Task<User> CreateUser(User newUser);
        Task<List<User>> GetAll();
        Task<bool> EmailExists(string email);
        Task<User> Login(LoginRequest user);
    }
}
