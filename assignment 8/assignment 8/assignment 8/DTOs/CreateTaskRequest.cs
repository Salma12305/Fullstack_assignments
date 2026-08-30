namespace assignment_8.DTOs
{
    public class CreateTaskRequest
    {
        public string Title { get; set; } = "";
        public string? Description { get; set; }
        public int UserId { get; set; }
        public DateTime? DueDate { get; set; }
    }
}
