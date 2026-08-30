using assignment_8.Models;

namespace assignment_8.Repositories
{
    public interface ITaskRepo
    {
        public Task<TaskItem> CreateTask(TaskItem newTask);
        public Task<TaskItem?> GetTaskById(int id);
        public Task<TaskItem> UpdateTask(TaskItem task);
    }
}