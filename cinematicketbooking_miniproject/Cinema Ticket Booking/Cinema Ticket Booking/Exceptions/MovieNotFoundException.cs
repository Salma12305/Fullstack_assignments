namespace Cinema_Ticket_Booking.Exceptions
{
    public class MovieNotFoundException:Exception
    {
        public MovieNotFoundException(string message) : base(message)
        {
        }
    }
}
