namespace Cinema_Ticket_Booking.Models
{
    public class MovieQueryParameters: PaginationParam
    {
        public string? Search { get; set; }
        public string? Genre { get; set; }
        public string? SortBy { get; set; }
        public string? Order { get; set; } = "asc";
    }
}
