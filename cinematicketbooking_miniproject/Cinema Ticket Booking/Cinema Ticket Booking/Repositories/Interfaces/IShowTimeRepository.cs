using Cinema_Ticket_Booking.Models;

namespace Cinema_Ticket_Booking.Repositories.Interfaces
{
    public interface IShowTimeRepository
    {
        Task<List<ShowTime>> GetAllAsync();
        Task<ShowTime?> GetByIdAsync(int id);
        Task<List<ShowTime>> GetByAuditoriumAsync(int auditoriumId, DateTime? date);
        Task AddAsync(ShowTime showTime);
        void Update(ShowTime showTime);
        void Delete(ShowTime showTime);
        Task<bool> HasBookingsAsync(int showTimeId);
        Task<bool> SaveChangesAsync();
    }
}
