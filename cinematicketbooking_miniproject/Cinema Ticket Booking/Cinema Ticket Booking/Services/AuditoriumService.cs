using Cinema_Ticket_Booking.DTOs;
using Cinema_Ticket_Booking.Models;
using Cinema_Ticket_Booking.Repositories.Interfaces;
using Cinema_Ticket_Booking.Services.Interfaces;
using Cinema_Ticket_Booking.Exceptions;
namespace Cinema_Ticket_Booking.Services
{
    public class AuditoriumService: IAuditoriumService
    {
        private readonly IAuditoriumRepository _auditoriumRepository;

        public AuditoriumService(IAuditoriumRepository auditoriumRepository)
        {
            _auditoriumRepository = auditoriumRepository;
        }

        public async Task<List<Auditorium>> GetAllAsync()
        {
            return await _auditoriumRepository.GetAllAsync();
        }

        public async Task<Auditorium> GetByIdAsync(int id)
        {
            var auditorium = await _auditoriumRepository.GetByIdAsync(id);

            if (auditorium == null)
            {
                throw new AuditoriumNotFoundException($"Auditorium with Id {id} was not found.");
            }

            return auditorium;
        }

        public async Task<Auditorium> CreateAsync(CreateAuditoriumDTO dto)
        {
            var auditorium = new Auditorium
            {
                RoomNumber = dto.RoomNumber,
                Capacity = dto.Capacity,
                Available = dto.Available,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _auditoriumRepository.AddAsync(auditorium);
            await _auditoriumRepository.SaveChangesAsync();

            return auditorium;
        }

        public async Task<Auditorium> UpdateAsync(int id, UpdateAuditoriumDTO dto)
        {
            var auditorium = await _auditoriumRepository.GetByIdAsync(id);

            if (auditorium == null)
            {
                throw new AuditoriumNotFoundException($"Auditorium with Id {id} was not found.");
            }

            auditorium.RoomNumber = dto.RoomNumber;
            auditorium.Capacity = dto.Capacity;
            auditorium.Available = dto.Available;
            auditorium.UpdatedAt = DateTime.UtcNow;

            _auditoriumRepository.Update(auditorium);
            await _auditoriumRepository.SaveChangesAsync();

            return auditorium;
        }

        public async Task DeleteAsync(int id)
        {
            var auditorium = await _auditoriumRepository.GetByIdAsync(id);

            if (auditorium == null)
            {
                throw new AuditoriumNotFoundException($"Auditorium with Id {id} was not found.");
            }

            var hasShowTimes = await _auditoriumRepository.HasShowTimesAsync(id);

            if (hasShowTimes)
            {
                throw new HasShowTimesException(
                    $"Cannot delete auditorium '{auditorium.RoomNumber}' because it has showtimes.");
            }

            _auditoriumRepository.Delete(auditorium);
            await _auditoriumRepository.SaveChangesAsync();
        }
    }
}
