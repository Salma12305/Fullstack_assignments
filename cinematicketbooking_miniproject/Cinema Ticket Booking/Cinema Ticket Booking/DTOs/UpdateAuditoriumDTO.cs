using System.ComponentModel.DataAnnotations;

namespace Cinema_Ticket_Booking.DTOs
{
    public class UpdateAuditoriumDTO
    {

        [Required]
        public int RoomNumber { get; set; }

        [Required]
        [Range(1, 1000)]
        public int Capacity { get; set; }

        public bool Available { get; set; }
    }
}
