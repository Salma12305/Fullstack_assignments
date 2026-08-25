using System.ComponentModel.DataAnnotations;

namespace Cinema_Ticket_Booking.DTOs
{
    public class CreateMovieDTO
    {
        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Genre { get; set; } = string.Empty;

        [Required]
        public DateTime ReleaseDate { get; set; }

        public bool AvailableInCinema { get; set; }
    }
}
