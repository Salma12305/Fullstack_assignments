using assignment_6.Models;
using assignment_6.Repositories;
namespace assignment_6.Services
{
    public class TaskServices : ITaskServices
    {
        private readonly ITaskRepo _taskRepo;

        public TaskServices(ITaskRepo taskRepo)
        {
            _taskRepo = taskRepo;
        }

        public async Task<TaskItem> CreateTask(TaskItem newTask)
        {
            return await _taskRepo.CreateTask(newTask);
        }

        public async Task<TaskItem> GetTaskById(int id)
        {
            return await _taskRepo.GetTaskById(id);
        }
    }
}
