using System.ComponentModel.DataAnnotations;

namespace assignment_10.DTOs
{
    public class UpdateTaskRequest
    {
        [Required]
        public string Title { get; set; } = "";

        public string? Description { get; set; }

        public bool IsCompleted { get; set; }
    }
}
