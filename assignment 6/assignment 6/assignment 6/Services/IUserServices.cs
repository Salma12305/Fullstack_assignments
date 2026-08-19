using assignment_6.Models;

namespace assignment_6.Services
{
    public interface IUserServices
    {
        public Task<User> CreateUser(User user);
        public Task<List<User>> GetAll();
    }
}
