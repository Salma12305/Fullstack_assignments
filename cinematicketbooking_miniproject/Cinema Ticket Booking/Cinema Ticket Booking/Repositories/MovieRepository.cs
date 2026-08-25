using Cinema_Ticket_Booking.Data;
using Cinema_Ticket_Booking.Models;
using Cinema_Ticket_Booking.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Cinema_Ticket_Booking .Repositories
{
    public class MovieRepository : IMovieRepository
    {
        private readonly CinemaDbContext _context;

        public MovieRepository(CinemaDbContext context)
        {
            _context = context;
        }

        public async Task<List<Movie>> GetAllAsync()
        {
            return await _context.Movies.ToListAsync();
        }

        public async Task<Movie?> GetByIdAsync(int id)
        {
            return await _context.Movies.FindAsync(id);
        }

        public async Task<Movie?> GetByNameAsync(string name)
        {
            return await _context.Movies
                .FirstOrDefaultAsync(m => m.Name.ToLower() == name.ToLower());
        }

        public async Task AddAsync(Movie movie)
        {
            await _context.Movies.AddAsync(movie);
        }

        public void Update(Movie movie)
        {
            _context.Movies.Update(movie);
        }

        public void Delete(Movie movie)
        {
            _context.Movies.Remove(movie);
        }

        public async Task<bool> HasShowTimesAsync(int movieId)
        {
            return await _context.ShowTimes.AnyAsync(s => s.MovieId == movieId);
        }

        public async Task<(List<Movie> Items, int TotalCount)> GetPagedAsync(MovieQueryParameters parameters)
        {
            var query = _context.Movies.AsQueryable();

            if (!string.IsNullOrWhiteSpace(parameters.Search))
            {
                query = query.Where(m => m.Name.Contains(parameters.Search));
            }

            if (!string.IsNullOrWhiteSpace(parameters.Genre))
            {
                query = query.Where(m => m.Genre == parameters.Genre);
            }

            var isDescending = parameters.Order != null && parameters.Order.ToLower() == "desc";

            if (parameters.SortBy != null && parameters.SortBy.ToLower() == "releasedate")
            {
                query = isDescending
                    ? query.OrderByDescending(m => m.ReleaseDate)
                    : query.OrderBy(m => m.ReleaseDate);
            }
            else
            {
                query = isDescending
                    ? query.OrderByDescending(m => m.Name)
                    : query.OrderBy(m => m.Name);
            }

            var totalCount = await query.CountAsync();

            var items = await query
                .Skip((parameters.Page - 1) * parameters.PageSize)
                .Take(parameters.PageSize)
                .ToListAsync();

            return (items, totalCount);
        }
        public async Task<bool> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }
    }
}