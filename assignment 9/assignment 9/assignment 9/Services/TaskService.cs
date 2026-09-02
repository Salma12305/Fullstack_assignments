using assignment_9.DTOs;
using assignment_9.Models;
using assignment_9.Repositories.Interfaces;
using assignment_9.Services.Interfaces;
namespace assignment_9.Services
{
    public class TaskService: ITaskService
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
    }
}
