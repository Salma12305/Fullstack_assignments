using assignment_6.Models;
namespace assignment_6.Repositories
{
    public interface ITaskRepo
    {
        public Task<TaskItem> CreateTask(TaskItem newTask);
        public Task<TaskItem> GetTaskById(int id);
    }
}
