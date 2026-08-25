using Cinema_Ticket_Booking.DTOs;
using Cinema_Ticket_Booking.Models;

namespace Cinema_Ticket_Booking.Services.Interfaces
{
    public interface IShowTimeService
    {
        Task<List<ShowTime>> GetAllAsync();
        Task<ShowTime> GetByIdAsync(int id);
        Task<List<ShowTime>> GetByAuditoriumAsync(int auditoriumId, DateTime? date);
        Task<ShowTime> CreateAsync(CreateShowTimeDTO dto);
        Task<ShowTime> UpdateAsync(int id, UpdateShowTimeDTO dto);
        Task DeleteAsync(int id);
    }
}
