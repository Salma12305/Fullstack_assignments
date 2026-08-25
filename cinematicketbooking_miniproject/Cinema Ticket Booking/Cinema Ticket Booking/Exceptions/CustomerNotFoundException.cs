namespace Cinema_Ticket_Booking.Exceptions
{
    public class CustomerNotFoundException:Exception
    {
        public CustomerNotFoundException(string message) : base(message)
        {
        }
    }
}
