using assignment_6.Models;

namespace assignment_6.Services
{
    public interface ITaskServices
    {
        public Task<TaskItem> CreateTask(TaskItem newTask);
        public Task<TaskItem> GetTaskById(int id);
    }
}
