using assignment4.Models;
namespace assignment4.Repositories
{
    public class Taskv1Repo : ITaskv1Repo
    {
        private readonly List<TaskV1> _tasks = new List<TaskV1>();
        public List<TaskV1> GetAll()
        {
            return _tasks;
        }
        public TaskV1? GetById(int id)
        {
            return _tasks.FirstOrDefault(t => t.Id == id);
        }
        public TaskV1 Add(TaskV1 task)
        {
            
            _tasks.Add(task);
            return task;
        }

    }
}
