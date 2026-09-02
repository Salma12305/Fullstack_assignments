using assignment_9.DTOs;
using assignment_9.Models;

namespace assignment_9.Services.Interfaces
{
    public interface ITaskService
    {
        Task<List<TaskItem>> GetAllForUser(int userId);
        Task<TaskItem> CreateTask(CreateTaskRequest request, int userId);
    }
}
