using assignment4.Models;

namespace assignment4.Repositories
{
    public interface ITaskv2Repo
    {
        List<TaskV2> GetAll();
        TaskV2? GetById(int id);
        TaskV2 Add(TaskV2 task);
    }
}
