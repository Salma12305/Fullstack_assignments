using Cinema_Ticket_Booking.Data;
using Cinema_Ticket_Booking.Models;
using Cinema_Ticket_Booking.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Cinema_Ticket_Booking.Repositories
{
    public class CustomerRepository: ICustomerRepository
    {
        private readonly CinemaDbContext _context;

        public CustomerRepository(CinemaDbContext context)
        {
            _context = context;
        }

        public async Task<List<Customer>> GetAllAsync()
        {
            return await _context.Customers.ToListAsync();
        }

        public async Task<Customer?> GetByIdAsync(int id)
        {
            return await _context.Customers.FindAsync(id);
        }

        public async Task<Customer?> GetByEmailAsync(string email)
        {
            return await _context.Customers.FirstOrDefaultAsync(c => c.Email.ToLower() == email.ToLower());
        }

        public async Task AddAsync(Customer customer)
        {
            await _context.Customers.AddAsync(customer);
        }

        public void Update(Customer customer)
        {
            _context.Customers.Update(customer);
        }

        public void Delete(Customer customer)
        {
            _context.Customers.Remove(customer);
        }
        public async Task<bool> HasBookingsAsync(int customerId)
        {
            return await _context.Bookings.AnyAsync(b => b.CustomerId == customerId);
        }

        public async Task<bool> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
