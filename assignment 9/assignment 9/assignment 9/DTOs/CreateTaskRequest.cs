using System.ComponentModel.DataAnnotations;

namespace assignment_9.DTOs
{
    public class CreateTaskRequest
    {
        [Required]
        public string Title { get; set; } = "";

        public string? Description { get; set; }
    }
}
