using assignment_8.Models;

namespace assignment_8.Repositories
{
    public interface IUserRepo
    {
        public Task<User> createuser(User user);
        public Task<List<User>> GetAll();
    }
}
