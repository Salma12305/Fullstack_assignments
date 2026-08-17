using assignment4.Models;

namespace assignment4.Services
{
    public interface ITaskv1Services
    {
        List<TaskV1> GetAll();
        TaskV1? GetById(int id);
        TaskV1 Add(TaskV1 task);
    }
}
