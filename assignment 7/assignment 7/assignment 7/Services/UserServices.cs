using assignment_7.Models;
using assignment_7.Repositories;

namespace assignment_7.Services
{
    public class UserServices : IUserServices
    {
        private readonly IUserRepo _userRepistory;

        public UserServices(IUserRepo userRepistory)
        {
            _userRepistory = userRepistory;
        }

        public async Task<User> CreateUser(User user)
        {
            return await _userRepistory.createuser(user);
        }

        public async Task<List<User>> GetAll()
        {
            return await _userRepistory.GetAll();
        }
    }
}
