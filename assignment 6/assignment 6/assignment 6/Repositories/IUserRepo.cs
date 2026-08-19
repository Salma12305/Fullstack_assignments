using assignment_6.Models;
namespace assignment_6.Repositories
{
    public interface IUserRepo
    {
        public Task<User> createuser(User user);
        public Task<List<User>> GetAll();
    }
}
