using System.ComponentModel.DataAnnotations;

namespace assignment_7.DTOs
{
    public class UpdateTaskRequest
    {
        [Required]
        [MaxLength(50)]
        public string Title { get; set; }

        [MaxLength(250)]
        public string? Description { get; set; }

        public bool IsCompleted { get; set; }

    }
}