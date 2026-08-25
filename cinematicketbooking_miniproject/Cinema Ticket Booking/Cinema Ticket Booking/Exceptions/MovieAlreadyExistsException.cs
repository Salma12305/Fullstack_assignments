namespace Cinema_Ticket_Booking.Exceptions
{
    public class MovieAlreadyExistsException:Exception
    {
        public MovieAlreadyExistsException(string message) : base(message)
        {

        }
    }
}
