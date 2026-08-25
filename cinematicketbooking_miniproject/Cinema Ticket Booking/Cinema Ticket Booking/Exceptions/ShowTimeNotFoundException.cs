namespace Cinema_Ticket_Booking.Exceptions
{
    public class ShowTimeNotFoundException:Exception
    {
        public ShowTimeNotFoundException(string message) : base(message)
        {
        }
    }
}
