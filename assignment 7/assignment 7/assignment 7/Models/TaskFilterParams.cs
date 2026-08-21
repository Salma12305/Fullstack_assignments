namespace assignment_7.Models
{
    public class TaskFilterParams
    {
        public string? Search { get; set; }
        public bool? IsCompleted { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
