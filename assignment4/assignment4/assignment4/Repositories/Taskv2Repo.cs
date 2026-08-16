using assignment4.Models;
namespace assignment4.Repositories
{
    public class Taskv2Repo : ITaskv2Repo
    {
        private readonly List<TaskV2> _tasks = new List<TaskV2>();
        public List<TaskV2> GetAll()
        {
            return _tasks;
        }
        public TaskV2? GetById(int id)
        {
            return _tasks.FirstOrDefault(t => t.Id == id);
        }
        public TaskV2 Add(TaskV2 task)
        {
            
            _tasks.Add(task);
            return task;
        }

    }
}
