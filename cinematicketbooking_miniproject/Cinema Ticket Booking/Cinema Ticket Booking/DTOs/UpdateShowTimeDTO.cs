using System.ComponentModel.DataAnnotations;

namespace Cinema_Ticket_Booking.DTOs
{
    public class UpdateShowTimeDTO
    {
        [Required]
        public int MovieId { get; set; }

        [Required]
        public int AuditoriumId { get; set; }

        [Required]
        public DateTime ShowTiming { get; set; }
    }
}
