namespace Cinema_Ticket_Booking.Exceptions
{
    public class AuditoriumNotFoundException: Exception
    {
        public AuditoriumNotFoundException(string message) : base(message)
        {
        }
    }
}
