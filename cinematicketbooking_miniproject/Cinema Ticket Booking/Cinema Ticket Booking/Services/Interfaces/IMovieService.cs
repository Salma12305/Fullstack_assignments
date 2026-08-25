using Cinema_Ticket_Booking.DTOs;
using Cinema_Ticket_Booking.Models;


namespace Cinema_Ticket_Booking.Services.Interfaces
{
    public interface IMovieService
    {
        Task<List<Movie>> GetAllAsync();
        Task<Movie> GetByIdAsync(int id);
        Task<Movie> CreateAsync(CreateMovieDTO dto);
        Task<Movie> UpdateAsync(int id, UpdateMovieDTO dto);
    
        Task<PagedResult<Movie>> GetPagedAsync(MovieQueryParameters parameters);
        Task DeleteAsync(int id);
    }
}
