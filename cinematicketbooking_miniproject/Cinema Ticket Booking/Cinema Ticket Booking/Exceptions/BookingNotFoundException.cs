namespace Cinema_Ticket_Booking.Exceptions
{
    public class BookingNotFoundException:Exception
    {
        public BookingNotFoundException(string message) : base(message)
        {
        }
    }
}
