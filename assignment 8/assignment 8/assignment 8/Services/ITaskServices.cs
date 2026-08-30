using assignment_8.DTOs;
using assignment_8.Models;

namespace assignment_8.Services
{
    public interface ITaskServices
    {
        public Task<TaskItem> CreateTask(CreateTaskRequest request);
        public Task<TaskItem?> GetTaskById(int id);
        public Task<TaskItem?> UpdateTask(int id, UpdateTaskRequest request);
    }
}