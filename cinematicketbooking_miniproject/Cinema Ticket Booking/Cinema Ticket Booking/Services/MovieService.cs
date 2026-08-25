using Cinema_Ticket_Booking.DTOs;
using Cinema_Ticket_Booking.Exceptions;
using Cinema_Ticket_Booking.Models;
using Cinema_Ticket_Booking.Repositories.Interfaces;
using Cinema_Ticket_Booking.Services.Interfaces;
namespace Cinema_Ticket_Booking.Services
{
    public class MovieService: IMovieService
    {
        private readonly IMovieRepository _movieRepository;

        public MovieService(IMovieRepository movieRepository)
        {
            _movieRepository = movieRepository;
        }

        public async Task<List<Movie>> GetAllAsync()
        {
            return await _movieRepository.GetAllAsync();
        }

        public async Task<Movie> GetByIdAsync(int id)
        {
            var movie = await _movieRepository.GetByIdAsync(id);

            if (movie == null)
            {
                throw new MovieNotFoundException($"Movie with Id {id} was not found.");
            }

            return movie;
        }

        public async Task<Movie> CreateAsync(CreateMovieDTO dto)
        {
            var existing = await _movieRepository.GetByNameAsync(dto.Name);

            if (existing != null)
            {
                throw new MovieAlreadyExistsException($"A movie named '{dto.Name}' already exists.");
            }

            var movie = new Movie
            {
                Name = dto.Name,
                Genre = dto.Genre,
                ReleaseDate = dto.ReleaseDate,
                AvailableInCinema = dto.AvailableInCinema,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _movieRepository.AddAsync(movie);
            await _movieRepository.SaveChangesAsync();

            return movie;
        }

        public async Task<Movie> UpdateAsync(int id, UpdateMovieDTO dto)
        {
            var movie = await _movieRepository.GetByIdAsync(id);

            if (movie == null)
            {
                throw new MovieNotFoundException($"Movie with Id {id} was not found.");
            }

            movie.Name = dto.Name;
            movie.Genre = dto.Genre;
            movie.ReleaseDate = dto.ReleaseDate;
            movie.AvailableInCinema = dto.AvailableInCinema;
            movie.UpdatedAt = DateTime.UtcNow;

            _movieRepository.Update(movie);
            await _movieRepository.SaveChangesAsync();

            return movie;
        }

        public async Task DeleteAsync(int id)
        {
            var movie = await _movieRepository.GetByIdAsync(id);

            if (movie == null)
            {
                throw new MovieNotFoundException($"Movie with Id {id} was not found.");
            }

            var hasShowTimes = await _movieRepository.HasShowTimesAsync(id);

            if (hasShowTimes)
            {
                throw new HasShowTimesException(
                    $"Cannot delete movie '{movie.Name}' because it has showtimes.");
            }

            _movieRepository.Delete(movie);
            await _movieRepository.SaveChangesAsync();
        }
        
        public async Task<PagedResult<Movie>> GetPagedAsync(MovieQueryParameters parameters)
        {
            var (items, totalCount) = await _movieRepository.GetPagedAsync(parameters);

            return new PagedResult<Movie>
            {
                Data = items,
                Page = parameters.Page,
                PageSize = parameters.PageSize,
                TotalCount = totalCount
            };
        }
    }
}
