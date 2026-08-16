using assignment4.Models;
    

namespace assignment4.Services
{
    public interface ITaskv2Services
    {
        List<TaskV2> GetAll();
        TaskV2? GetById(int id);
        TaskV2 Add(TaskV2 task);
    }
}
