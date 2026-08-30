using assignment_8.DTOs;
using assignment_8.Models;
using assignment_8.Repositories;

namespace assignment_8.Services
{
    public class TaskServices : ITaskServices
    {
        private readonly ITaskRepo _taskRepo;

        public TaskServices(ITaskRepo taskRepo)
        {
            _taskRepo = taskRepo;
        }

        public async Task<TaskItem> CreateTask(CreateTaskRequest request)
        {
            var task = new TaskItem
            {
                Title = request.Title,
                Description = request.Description ?? "",
                UserId = request.UserId,
                DueDate = request.DueDate
            };

            return await _taskRepo.CreateTask(task);
        }

        public async Task<TaskItem?> GetTaskById(int id)
        {
            return await _taskRepo.GetTaskById(id);
        }

        public async Task<TaskItem?> UpdateTask(int id, UpdateTaskRequest request)
        {
            var existing = await _taskRepo.GetTaskById(id);
            if (existing == null) return null;

            existing.Title = request.Title;
            existing.Description = request.Description ?? "";
            existing.IsCompleted = request.IsCompleted;
            existing.DueDate = request.DueDate;

            return await _taskRepo.UpdateTask(existing);
        }
    }
}