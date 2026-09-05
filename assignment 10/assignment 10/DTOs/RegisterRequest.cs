using System.ComponentModel.DataAnnotations;

namespace assignment_10.DTOs
{
    public class RegisterRequest
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = "";

        [Required]
        [MinLength(8)]
        public string Password { get; set; } = "";

        public string Role { get; set; } = "User";
    }
}
