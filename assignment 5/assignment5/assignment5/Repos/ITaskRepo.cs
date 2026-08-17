using assignment5.Models;


namespace assignment5.Repos
{
    public interface ITaskRepo
    {
        public Tasks CreateTask(Tasks task);
        IEnumerable<Tasks> GetAll();
    }
}
