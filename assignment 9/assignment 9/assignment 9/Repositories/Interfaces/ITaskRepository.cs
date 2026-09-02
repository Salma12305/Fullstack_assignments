using assignment_9.Models;

namespace assignment_9.Repositories.Interfaces
{
    public interface ITaskRepository
    {
        Task<List<TaskItem>> GetAllByUser(int userId);
        Task<TaskItem> Create(TaskItem task);
    }
}
