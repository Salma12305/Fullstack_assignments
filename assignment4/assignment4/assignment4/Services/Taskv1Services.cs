using assignment4.Models;
using assignment4.Repositories;
namespace assignment4.Services
{
    public class Taskv1Services: ITaskv1Services
    {
        private readonly ITaskv1Repo _taskv1Repo;

        public Taskv1Services(ITaskv1Repo taskv1Repo)
        {
            _taskv1Repo = taskv1Repo;
        }

        public List<TaskV1> GetAll()
        {
            return _taskv1Repo.GetAll();
        }
        public TaskV1? GetById(int id)
        {
            return _taskv1Repo.GetById(id);
        }
        public TaskV1 Add(TaskV1 task)
        {
            return _taskv1Repo.Add(task);
        }
    }
}
