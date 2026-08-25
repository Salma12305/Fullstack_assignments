using Cinema_Ticket_Booking.DTOs;
using Cinema_Ticket_Booking.Models;

namespace Cinema_Ticket_Booking.Services.Interfaces
{
    public interface IBookingService
    {
        Task<List<Booking>> GetAllAsync();
        Task<Booking> GetByIdAsync(int id);
        Task<List<Booking>> GetByCustomerIdAsync(int customerId);
        Task<List<Booking>> GetByShowTimeIdAsync(int showTimeId);
        Task<Booking> CreateAsync(CreateBookingDTO dto);
        Task<Booking> CancelAsync(int id);
        Task<Booking> ConfirmAsync(int id);
        Task<List<Booking>> GetFilteredAsync(BookingQueryParameters parameters);
    }
}
