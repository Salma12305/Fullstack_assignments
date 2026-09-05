using System.ComponentModel.DataAnnotations;

namespace assignment_10.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        [EmailAddress]
        [MaxLength(100)]
        public string Email { get; set; } = "";

        [Required]
        public string PasswordHash { get; set; } = "";


        public string Role { get; set; } = "User";
    }
}
