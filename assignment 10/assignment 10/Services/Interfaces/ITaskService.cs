using assignment_10.DTOs;
using assignment_10.Models;


namespace assignment_10.Services.Interfaces
{
    public interface ITaskService
    {
        Task<List<TaskItem>> GetAllForUser(int userId);
        Task<TaskItem?> GetById(int id);
        Task<TaskItem> CreateTask(CreateTaskRequest request, int userId);
        Task UpdateTask(TaskItem task, UpdateTaskRequest request);
        Task DeleteTask(TaskItem task);
    }
}