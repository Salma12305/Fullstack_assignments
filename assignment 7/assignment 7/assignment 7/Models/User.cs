namespace assignment_7.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public ICollection<TaskItem> Items { get; set; } = new List<TaskItem>();

    }
}
