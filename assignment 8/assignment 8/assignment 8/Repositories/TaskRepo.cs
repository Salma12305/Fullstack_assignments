using assignment_8.Data;
using assignment_8.Models;
using Microsoft.EntityFrameworkCore;

namespace assignment_8.Repositories
{
    public class TaskRepo : ITaskRepo
    {
        private readonly AppDbContext _dbcontext;

        public TaskRepo(AppDbContext dbcontext)
        {
            _dbcontext = dbcontext;
        }


        public async Task<TaskItem> CreateTask(TaskItem newTask)
        {
            _dbcontext.TaskItems.Add(newTask);
            await _dbcontext.SaveChangesAsync();
            return newTask;
        }

        public async Task<TaskItem?> GetTaskById(int id)
        {
            var query = _dbcontext.TaskItems.AsQueryable();

            query = query.Include(t => t.User).Where(t => t.Id == id);

            var task = await query.SingleOrDefaultAsync();

            return task;
        }

        public async Task<TaskItem> UpdateTask(TaskItem task)
        {
            await _dbcontext.SaveChangesAsync();
            return task;
        }
    }
}