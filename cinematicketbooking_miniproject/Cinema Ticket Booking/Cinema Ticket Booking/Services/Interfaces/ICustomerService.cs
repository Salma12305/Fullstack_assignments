using Cinema_Ticket_Booking.DTOs;
using Cinema_Ticket_Booking.Models;

namespace Cinema_Ticket_Booking.Services.Interfaces
{
    public interface ICustomerService
    {
        Task<List<Customer>> GetAllAsync();
        Task<Customer> GetByIdAsync(int id);
        Task<Customer> CreateAsync(CreateCustomerDTO dto);
        Task DeleteAsync(int id);
    }
}
