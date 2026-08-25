using Cinema_Ticket_Booking.Models;

namespace Cinema_Ticket_Booking.Repositories.Interfaces
{
    public interface ICustomerRepository
    {
        Task<List<Customer>> GetAllAsync();
        Task<Customer?> GetByIdAsync(int id);
        Task<Customer?> GetByEmailAsync(string email);
        Task AddAsync(Customer customer);
        void Update(Customer customer);
        void Delete(Customer customer);
        Task<bool> HasBookingsAsync(int customerId);
        Task<bool> SaveChangesAsync();
    }
}
