using Cinema_Ticket_Booking.Enums;

namespace Cinema_Ticket_Booking.Models
{
    public class BookingQueryParameters
    {
        public int? CustomerId { get; set; }
        public string? CustomerName { get; set; }
        public int? ShowTimeId { get; set; }
        public BookingStatus? Status { get; set; }
    }
}
