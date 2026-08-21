using assignment_7.Models;

namespace assignment_7.Repositories
{
    public interface IUserRepo
    {
        public Task<User> createuser(User user);
        public Task<List<User>> GetAll();
    }
}
