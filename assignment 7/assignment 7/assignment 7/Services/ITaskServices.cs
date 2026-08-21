using assignment_7.DTOs;
using assignment_7.Models;

namespace assignment_7.Services
{
    public interface ITaskServices
    {
        Task<TaskItemDto> CreateTask(CreateTaskRequest request);
        Task<TaskItemDto?> GetTaskById(int id);
        Task<PagedResult<TaskItemDto>> GetAll(TaskFilterParams filter);
        Task<TaskItemDto?> UpdateTask(int id, UpdateTaskRequest request);
        Task<bool> DeleteTask(int id);
    }
}