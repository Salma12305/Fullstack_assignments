namespace Cinema_Ticket_Booking.DTOs
{
    public class ShowTimeDTO
    {
        public int Id { get; set; }
        public DateTime ShowTiming { get; set; }

        public int MovieId { get; set; }
        public string MovieName { get; set; } 

        public int AuditoriumId { get; set; }
        public int AuditoriumRoomNumber { get; set; }
    }
}
