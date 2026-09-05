using assignment_10.Models;


namespace assignment_10.Repositories.Interfaces
{
    public interface ITaskRepository
    {
        Task<List<TaskItem>> GetAllByUser(int userId);
        Task<TaskItem?> GetById(int id);
        Task<TaskItem> Create(TaskItem task);
        Task Update(TaskItem task);
        Task Delete(TaskItem task);
    }
}