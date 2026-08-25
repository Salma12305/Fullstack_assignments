using Cinema_Ticket_Booking.Data;
using Cinema_Ticket_Booking.Models;
using Cinema_Ticket_Booking.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Cinema_Ticket_Booking.Repositories
{
    public class AuditoriumRepository: IAuditoriumRepository
    {
        private readonly CinemaDbContext _context;
        public AuditoriumRepository(CinemaDbContext context)
        {
            _context = context;
        }
        public async Task<List<Auditorium>> GetAllAsync()
        {
            return await _context.Auditoriums.ToListAsync();
        }

        public async Task<Auditorium?> GetByIdAsync(int id)
        {
            return await _context.Auditoriums.FindAsync(id);
        }


        public async Task AddAsync(Auditorium auditorium)
        {
            await _context.Auditoriums.AddAsync(auditorium);
        }

        public void Update(Auditorium auditorium)
        {
            _context.Auditoriums.Update(auditorium);
        }

        public void Delete(Auditorium auditorium)
        {
            _context.Auditoriums.Remove(auditorium);
        }
        public async Task<bool> HasShowTimesAsync(int auditoriumId)
        {
            return await _context.ShowTimes.AnyAsync(s => s.AuditoriumId == auditoriumId);
        }
        public async Task<bool> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }

    }
}
