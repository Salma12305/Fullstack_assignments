using assignment4.Models;

namespace assignment4.Repositories
{
    public interface ITaskv1Repo
    {
        List<TaskV1> GetAll();
        TaskV1? GetById(int id);
        TaskV1 Add(TaskV1 task);
    }
}
