using Cinema_Ticket_Booking.DTOs;
using Cinema_Ticket_Booking.Exceptions;
using Cinema_Ticket_Booking.Models;
using Cinema_Ticket_Booking.Repositories.Interfaces;
using Cinema_Ticket_Booking.Services.Interfaces;
namespace Cinema_Ticket_Booking.Services
{
    public class ShowTimeService: IShowTimeService
    {
        private readonly IShowTimeRepository _showTimeRepository;
        private readonly IMovieRepository _movieRepository;
        private readonly IAuditoriumRepository _auditoriumRepository;

        public ShowTimeService(IShowTimeRepository showTimeRepository,IMovieRepository movieRepository,IAuditoriumRepository auditoriumRepository)
        {
            _showTimeRepository = showTimeRepository;
            _movieRepository = movieRepository;
            _auditoriumRepository = auditoriumRepository;
        }

        public async Task<List<ShowTime>> GetAllAsync()
        {
            return await _showTimeRepository.GetAllAsync();
        }

        public async Task<ShowTime> GetByIdAsync(int id)
        {
            var showTime = await _showTimeRepository.GetByIdAsync(id);

            if (showTime == null)
            {
                throw new ShowTimeNotFoundException($"ShowTime with Id {id} was not found.");
            }

            return showTime;
        }

        public async Task<List<ShowTime>> GetByAuditoriumAsync(int auditoriumId, DateTime? date)
        {
            return await _showTimeRepository.GetByAuditoriumAsync(auditoriumId, date);
        }

        public async Task<ShowTime> CreateAsync(CreateShowTimeDTO dto)
        {
            var movie = await _movieRepository.GetByIdAsync(dto.MovieId);

            if (movie == null)
            {
                throw new MovieNotFoundException($"Movie with Id {dto.MovieId} was not found.");
            }

            if (!movie.AvailableInCinema)
            {
                throw new MovieNotFoundException(
                    $"Movie '{movie.Name}' is not currently available in cinema and cannot be scheduled.");
            }

            var auditorium = await _auditoriumRepository.GetByIdAsync(dto.AuditoriumId);

            if (auditorium == null)
            {
                throw new AuditoriumNotFoundException($"Auditorium with Id {dto.AuditoriumId} was not found.");
            }

            var showTime = new ShowTime
            {
                MovieId = dto.MovieId,
                AuditoriumId = dto.AuditoriumId,
                ShowTiming = dto.ShowTiming,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _showTimeRepository.AddAsync(showTime);
            await _showTimeRepository.SaveChangesAsync();

            return showTime;
        }

        public async Task DeleteAsync(int id)
        {
            var showTime = await _showTimeRepository.GetByIdAsync(id);

            if (showTime == null)
            {
                throw new ShowTimeNotFoundException($"ShowTime with Id {id} was not found.");
            }

            var hasBookings = await _showTimeRepository.HasBookingsAsync(id);

            if (hasBookings)
            {
                throw new HasBookingExeception(
                    $"Cannot delete this showtime because it has bookings.");
            }

            _showTimeRepository.Delete(showTime);
            await _showTimeRepository.SaveChangesAsync();
        }

        public async Task<ShowTime> UpdateAsync(int id, UpdateShowTimeDTO dto)
        {
            var showTime = await _showTimeRepository.GetByIdAsync(id);

            if (showTime == null)
            {
                throw new ShowTimeNotFoundException($"ShowTime with Id {id} was not found.");
            }

            var movie = await _movieRepository.GetByIdAsync(dto.MovieId);

            if (movie == null)
            {
                throw new MovieNotFoundException($"Movie with Id {dto.MovieId} was not found.");
            }

            if (!movie.AvailableInCinema)
            {
                throw new InvalidOperationException(
                    $"Movie '{movie.Name}' is not currently available in cinema and cannot be scheduled.");
            }

            var auditorium = await _auditoriumRepository.GetByIdAsync(dto.AuditoriumId);

            if (auditorium == null)
            {
                throw new AuditoriumNotFoundException($"Auditorium with Id {dto.AuditoriumId} was not found.");
            }

            showTime.MovieId = dto.MovieId;
            showTime.AuditoriumId = dto.AuditoriumId;
            showTime.ShowTiming = dto.ShowTiming;
            showTime.UpdatedAt = DateTime.UtcNow;

            _showTimeRepository.Update(showTime);
            await _showTimeRepository.SaveChangesAsync();

            return showTime;
        }
    }
}
