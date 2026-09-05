using assignment_10.DTOs;
using assignment_10.Models;
using assignment_10.Repositories.Interfaces;
using assignment_10.Services.Interfaces;


namespace assignment_10.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _taskRepository;

        public TaskService(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public async Task<List<TaskItem>> GetAllForUser(int userId)
        {
            return await _taskRepository.GetAllByUser(userId);
        }

        public async Task<TaskItem?> GetById(int id)
        {
            return await _taskRepository.GetById(id);
        }

        public async Task<TaskItem> CreateTask(CreateTaskRequest request, int userId)
        {
            var task = new TaskItem
            {
                Title = request.Title,
                Description = request.Description,
                UserId = userId
            };

            return await _taskRepository.Create(task);
        }

        public async Task UpdateTask(TaskItem task, UpdateTaskRequest request)
        {
            task.Title = request.Title;
            task.Description = request.Description;
            task.IsCompleted = request.IsCompleted;

            await _taskRepository.Update(task);
        }

        public async Task DeleteTask(TaskItem task)
        {
            await _taskRepository.Delete(task);
        }
    }
}