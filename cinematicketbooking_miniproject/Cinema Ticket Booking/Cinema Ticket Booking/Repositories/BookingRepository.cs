using Cinema_Ticket_Booking.Data;
using Cinema_Ticket_Booking.Models;
using Microsoft.EntityFrameworkCore;
using Cinema_Ticket_Booking.Repositories.Interfaces;

namespace Cinema_Ticket_Booking.Repositories
{
    public class BookingRepository: IBookingRepository
    {
        private readonly CinemaDbContext _context;

        public BookingRepository(CinemaDbContext context)
        {
            _context = context;
        }

        public async Task<List<Booking>> GetAllAsync()
        {
            return await _context.Bookings
                .Include(b => b.Customer)
                .Include(b => b.ShowTime).ThenInclude(s => s.Movie)
                .Include(b => b.ShowTime).ThenInclude(s => s.Auditorium)
                .ToListAsync();
        }

        public async Task<Booking?> GetByIdAsync(int id)
        {
            return await _context.Bookings
                .Include(b => b.Customer)
                .Include(b => b.ShowTime).ThenInclude(s => s.Movie)
                .Include(b => b.ShowTime).ThenInclude(s => s.Auditorium)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task<List<Booking>> GetByCustomerIdAsync(int customerId)
        {
            return await _context.Bookings
                .Include(b => b.Customer)
                .Include(b => b.ShowTime).ThenInclude(s => s.Movie)
                .Include(b => b.ShowTime).ThenInclude(s => s.Auditorium)
                .Where(b => b.CustomerId == customerId)
                .ToListAsync();
        }

        public async Task<List<Booking>> GetByShowTimeIdAsync(int showTimeId)
        {
            return await _context.Bookings
                .Include(b => b.Customer)
                .Include(b => b.ShowTime).ThenInclude(s => s.Movie)
                .Include(b => b.ShowTime).ThenInclude(s => s.Auditorium)
                .Where(b => b.ShowTimeId == showTimeId)
                .ToListAsync();
        }

        public async Task AddAsync(Booking booking)
        {
            await _context.Bookings.AddAsync(booking);
        }

        public void Update(Booking booking)
        {
            _context.Bookings.Update(booking);
        }

        public void Delete(Booking booking)
        {
            _context.Bookings.Remove(booking);
        }


        public async Task<List<Booking>> GetFilteredAsync(BookingQueryParameters parameters)
        {
            var query = _context.Bookings
                .Include(b => b.Customer)
                .Include(b => b.ShowTime).ThenInclude(s => s.Movie)
                .Include(b => b.ShowTime).ThenInclude(s => s.Auditorium)
                .AsQueryable();

            if (parameters.CustomerId.HasValue)
            {
                query = query.Where(b => b.CustomerId == parameters.CustomerId.Value);
            }

            if (!string.IsNullOrWhiteSpace(parameters.CustomerName))
            {
                query = query.Where(b => b.Customer.Name.Contains(parameters.CustomerName));
            }

            if (parameters.ShowTimeId.HasValue)
            {
                query = query.Where(b => b.ShowTimeId == parameters.ShowTimeId.Value);
            }

            if (parameters.Status.HasValue)
            {
                query = query.Where(b => b.Status == parameters.Status.Value);
            }

            return await query.ToListAsync();
        }
        public async Task<bool> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
