using Cinema_Ticket_Booking.Models;

namespace Cinema_Ticket_Booking.Repositories.Interfaces
{
    public interface IAuditoriumRepository
    {
        Task<List<Auditorium>> GetAllAsync();
        Task<Auditorium?> GetByIdAsync(int id);
        Task AddAsync(Auditorium auditorium);
        void Update(Auditorium auditorium);
        void Delete(Auditorium auditorium);
        Task<bool> HasShowTimesAsync(int auditoriumId);
        Task<bool> SaveChangesAsync();
    }
}
