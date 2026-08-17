
using assignment5.Models;

namespace assignment5.Services
{
    public interface ITaskService
    {
        public Tasks CreateTask(Tasks task);
        public PagedResult<Tasks> GetAll(TaskFilterParams param);
    }
}
