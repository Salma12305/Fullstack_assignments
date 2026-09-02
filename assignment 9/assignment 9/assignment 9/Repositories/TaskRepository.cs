using assignment_9.Data;
using assignment_9.Models;
using assignment_9.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace assignment_9.Repositories
{
    public class TaskRepository: ITaskRepository
    {
        private AppDbContext _dbContext;

        public TaskRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<TaskItem>> GetAllByUser(int userId)
        {
            return await _dbContext.Tasks
                .Where(t => t.UserId == userId)
                .ToListAsync();
        }

        public async Task<TaskItem> Create(TaskItem task)
        {
            _dbContext.Tasks.Add(task);
            await _dbContext.SaveChangesAsync();
            return task;
        }
    }
}
