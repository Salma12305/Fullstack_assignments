using System.ComponentModel.DataAnnotations;

namespace Cinema_Ticket_Booking.DTOs
{
    public class CreateCustomerDTO
    {
        [Required]
        [StringLength(150)]
        public string Name { get; set; } 

        [Required]
        [EmailAddress]
        public string Email { get; set; } 
    }
}
