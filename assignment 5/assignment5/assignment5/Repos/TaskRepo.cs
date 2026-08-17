using assignment5.Models;
using System.Collections.Generic;

namespace assignment5.Repos
{
    public class TaskRepo : ITaskRepo
    {
        private List<Tasks> _tasks = new List<Tasks>();

        public Tasks CreateTask(Tasks task)
        {
            _tasks.Add(task);
            return task;
        }

        public IEnumerable<Tasks> GetAll()
        {
            return _tasks;
        }
    }
}
