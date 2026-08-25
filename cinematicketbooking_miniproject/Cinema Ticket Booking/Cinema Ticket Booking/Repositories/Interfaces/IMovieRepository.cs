using Cinema_Ticket_Booking.Models;

namespace Cinema_Ticket_Booking.Repositories.Interfaces
{
    public interface IMovieRepository
    {
        Task<List<Movie>> GetAllAsync();
        Task<Movie?> GetByIdAsync(int id);
        Task<Movie?> GetByNameAsync(string name);
        Task AddAsync(Movie movie);
        void Update(Movie movie);
        void Delete(Movie movie);
        Task<bool> HasShowTimesAsync(int movieId);
 
        Task<(List<Movie> Items, int TotalCount)> GetPagedAsync(MovieQueryParameters parameters);
        Task<bool> SaveChangesAsync();
    }
}