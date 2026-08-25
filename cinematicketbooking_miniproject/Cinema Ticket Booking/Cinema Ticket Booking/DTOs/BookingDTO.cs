using Cinema_Ticket_Booking.Enums;

namespace Cinema_Ticket_Booking.DTOs
{
    public class BookingDTO
    {
        public int Id { get; set; }
        public DateTime BookingDate { get; set; }
        public BookingStatus Status { get; set; }

        public int CustomerId { get; set; }
        public string CustomerName { get; set; } 
        public string CustomerEmail { get; set; } 

        public int ShowTimeId { get; set; }
        public DateTime ShowTiming { get; set; }
        public string MovieName { get; set; } 
        public int AuditoriumRoomNumber { get; set; }
    }
}
