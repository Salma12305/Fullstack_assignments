using Cinema_Ticket_Booking.Data;
using Cinema_Ticket_Booking.Models;
using Microsoft.EntityFrameworkCore;
using Cinema_Ticket_Booking.Repositories.Interfaces;

namespace Cinema_Ticket_Booking.Repositories
{
    public class ShowTimeRepository : IShowTimeRepository
    {
        private readonly CinemaDbContext _context;

        public ShowTimeRepository(CinemaDbContext context)
        {
            _context = context;
        }

        public async Task<List<ShowTime>> GetAllAsync()
        {
            return await _context.ShowTimes
                .Include(s => s.Movie)
                .Include(s => s.Auditorium)
                .ToListAsync();
        }

        public async Task<ShowTime?> GetByIdAsync(int id)
        {
            return await _context.ShowTimes
                .Include(s => s.Movie)
                .Include(s => s.Auditorium)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<List<ShowTime>> GetByAuditoriumAsync(int auditoriumId, DateTime? date)
        {
            var query = _context.ShowTimes
                .Include(s => s.Movie)
                .Include(s => s.Auditorium)
                .Where(s => s.AuditoriumId == auditoriumId);

            if (date.HasValue)
            {
                query = query.Where(s => s.ShowTiming.Date == date.Value.Date);
            }

            return await query.ToListAsync();
        }

        public async Task AddAsync(ShowTime showTime)
        {
            await _context.ShowTimes.AddAsync(showTime);
        }

        public void Update(ShowTime showTime)
        {
            _context.ShowTimes.Update(showTime);
        }

        public void Delete(ShowTime showTime)
        {
            _context.ShowTimes.Remove(showTime);
        }
        public async Task<bool> HasBookingsAsync(int showTimeId)
        {
            return await _context.Bookings.AnyAsync(b => b.ShowTimeId == showTimeId);
        }
        public async Task<bool> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
