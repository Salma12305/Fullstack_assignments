using Cinema_Ticket_Booking.Models;

namespace Cinema_Ticket_Booking.Repositories.Interfaces
{
    public interface IBookingRepository
    {
        Task<List<Booking>> GetAllAsync();
        Task<Booking?> GetByIdAsync(int id);
        Task<List<Booking>> GetByCustomerIdAsync(int customerId);
        Task<List<Booking>> GetByShowTimeIdAsync(int showTimeId);
        Task AddAsync(Booking booking);
        void Update(Booking booking);
        void Delete(Booking booking);
       
        Task<List<Booking>> GetFilteredAsync(BookingQueryParameters parameters);
        Task<bool> SaveChangesAsync();
    }
}
