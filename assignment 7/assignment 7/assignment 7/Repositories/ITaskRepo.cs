using assignment_7.Models;

namespace assignment_7.Repositories
{
    public interface ITaskRepo
    {
        Task<TaskItem?> GetByIdAsync(int id);
        Task<PagedResult<TaskItem>> GetAllAsync(TaskFilterParams filter);
        Task<TaskItem> CreateAsync(TaskItem task);
        Task<TaskItem?> UpdateAsync(TaskItem task);
        Task<bool> DeleteAsync(int id);
    }
}