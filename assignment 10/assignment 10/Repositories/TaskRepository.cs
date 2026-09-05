using assignment_10.Data;
using assignment_10.Models;
using assignment_10.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace assignment_10.Repositories
{
    public class TaskRepository : ITaskRepository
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

        public async Task<TaskItem?> GetById(int id)
        {
            return await _dbContext.Tasks.FindAsync(id);
        }

        public async Task<TaskItem> Create(TaskItem task)
        {
            _dbContext.Tasks.Add(task);
            await _dbContext.SaveChangesAsync();
            return task;
        }

        public async Task Update(TaskItem task)
        {
            _dbContext.Tasks.Update(task);
            await _dbContext.SaveChangesAsync();
        }

        public async Task Delete(TaskItem task)
        {
            _dbContext.Tasks.Remove(task);
            await _dbContext.SaveChangesAsync();
        }
    }
}