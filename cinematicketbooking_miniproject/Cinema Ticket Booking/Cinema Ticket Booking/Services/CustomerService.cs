using Cinema_Ticket_Booking.DTOs;
using Cinema_Ticket_Booking.Exceptions;
using Cinema_Ticket_Booking.Models;
using Cinema_Ticket_Booking.Repositories.Interfaces;
using Cinema_Ticket_Booking.Services.Interfaces;

namespace Cinema_Ticket_Booking.Services
{
    public class CustomerService: ICustomerService
    {
        private readonly ICustomerRepository _customerRepository;

        public CustomerService(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        public async Task<List<Customer>> GetAllAsync()
        {
            return await _customerRepository.GetAllAsync();
        }

        public async Task<Customer> GetByIdAsync(int id)
        {
            var customer = await _customerRepository.GetByIdAsync(id);

            if (customer == null)
            {
                throw new CustomerNotFoundException($"Customer with Id {id} was not found.");
            }

            return customer;
        }

        public async Task<Customer> CreateAsync(CreateCustomerDTO dto)
        {
            var customer = new Customer
            {
                Name = dto.Name,
                Email = dto.Email,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _customerRepository.AddAsync(customer);
            await _customerRepository.SaveChangesAsync();

            return customer;
        }

        public async Task DeleteAsync(int id)
        {
            var customer = await _customerRepository.GetByIdAsync(id);

            if (customer == null)
            {
                throw new CustomerNotFoundException($"Customer with Id {id} was not found.");
            }

            var hasBookings = await _customerRepository.HasBookingsAsync(id);

            if (hasBookings)
            {
                throw new HasBookingExeception(
                    $"Cannot delete customer '{customer.Name}' because they have a bookings.");
            }

            _customerRepository.Delete(customer);
            await _customerRepository.SaveChangesAsync();
        }
    }
}
