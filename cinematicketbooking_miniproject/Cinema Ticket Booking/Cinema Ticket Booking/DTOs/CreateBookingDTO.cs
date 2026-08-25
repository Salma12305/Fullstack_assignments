using System.ComponentModel.DataAnnotations;

namespace Cinema_Ticket_Booking.DTOs
{
    public class CreateBookingDTO
    {
        [Required]
        [StringLength(150)]
        public string CustomerName { get; set; }

        [Required]
        [EmailAddress]
        public string CustomerEmail { get; set; } 

        [Required]
        public int ShowTimeId { get; set; }
    }
}
