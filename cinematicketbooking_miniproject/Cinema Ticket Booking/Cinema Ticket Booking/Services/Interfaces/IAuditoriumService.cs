using Cinema_Ticket_Booking.DTOs;
using Cinema_Ticket_Booking.Models;

namespace Cinema_Ticket_Booking.Services.Interfaces
{
    public interface IAuditoriumService
    {
        Task<List<Auditorium>> GetAllAsync();
        Task<Auditorium> GetByIdAsync(int id);
        Task<Auditorium> CreateAsync(CreateAuditoriumDTO dto);
        Task<Auditorium> UpdateAsync(int id, UpdateAuditoriumDTO dto);
        Task DeleteAsync(int id);
    }
}
