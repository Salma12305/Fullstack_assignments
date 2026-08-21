using assignment_7.Models;

namespace assignment_7.Services
{
    public interface IUserServices
    {
        public Task<User> CreateUser(User user);
        public Task<List<User>> GetAll();
    }
}
