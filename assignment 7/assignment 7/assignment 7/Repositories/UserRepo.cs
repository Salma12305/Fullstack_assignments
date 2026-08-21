using assignment_7.Data;
using assignment_7.Models;

using Microsoft.EntityFrameworkCore;

namespace assignment_7.Repositories
{
    public class UserRepo : IUserRepo
    {
        private readonly AppDbContext _dbcontext;
        public UserRepo(AppDbContext context)
        {
            _dbcontext = context;
        }
        public async Task<User> createuser(User user)
        {
            _dbcontext.Users.Add(user);
            await _dbcontext.SaveChangesAsync();

            return user;
        }

        public async Task<List<User>> GetAll()
        {
            return await _dbcontext.Users.ToListAsync();
        }
    }
}
