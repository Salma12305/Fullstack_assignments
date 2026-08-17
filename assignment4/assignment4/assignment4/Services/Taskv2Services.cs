using assignment4.Models;
using assignment4.Repositories;
namespace assignment4.Services
{
    public class Taskv2Services : ITaskv2Services
    {
        private readonly ITaskv2Repo _taskv2Repo;

        public Taskv2Services(ITaskv2Repo taskv2Repo)
        {
            _taskv2Repo = taskv2Repo;
        }

        public List<TaskV2> GetAll()
        {
            return _taskv2Repo.GetAll();
        }

        public TaskV2? GetById(int id)
        {
            return _taskv2Repo.GetById(id);
        }

        public TaskV2 Add(TaskV2 task)
        {
            return _taskv2Repo.Add(task);
        }
    }
}
