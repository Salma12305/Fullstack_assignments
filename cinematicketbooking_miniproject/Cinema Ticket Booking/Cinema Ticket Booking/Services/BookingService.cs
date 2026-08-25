using Cinema_Ticket_Booking.DTOs;
using Cinema_Ticket_Booking.Enums;
using Cinema_Ticket_Booking.Exceptions;
using Cinema_Ticket_Booking.Models;
using Cinema_Ticket_Booking.Repositories.Interfaces;
using Cinema_Ticket_Booking.Services.Interfaces;
namespace Cinema_Ticket_Booking.Services
{
    public class BookingService: IBookingService
    {
        private readonly IBookingRepository _bookingRepository;
        private readonly IShowTimeRepository _showTimeRepository;
        private readonly ICustomerRepository _customerRepository;

        public BookingService(IBookingRepository bookingRepository,IShowTimeRepository showTimeRepository,ICustomerRepository customerRepository)
        {
            _bookingRepository = bookingRepository;
            _showTimeRepository = showTimeRepository;
            _customerRepository = customerRepository;
        }

        public async Task<List<Booking>> GetAllAsync()
        {
            return await _bookingRepository.GetAllAsync();
        }

        public async Task<Booking> GetByIdAsync(int id)
        {
            var booking = await _bookingRepository.GetByIdAsync(id);

            if (booking == null)
            {
                throw new BookingNotFoundException($"Booking with Id {id} was not found.");
            }

            return booking;
        }

        public async Task<List<Booking>> GetByCustomerIdAsync(int customerId)
        {
            return await _bookingRepository.GetByCustomerIdAsync(customerId);
        }

        public async Task<List<Booking>> GetByShowTimeIdAsync(int showTimeId)
        {
            return await _bookingRepository.GetByShowTimeIdAsync(showTimeId);
        }

        public async Task<Booking> CreateAsync(CreateBookingDTO dto)
        {
            var showTime = await _showTimeRepository.GetByIdAsync(dto.ShowTimeId);

            if (showTime == null)
            {
                throw new ShowTimeNotFoundException($"ShowTime with Id {dto.ShowTimeId} was not found.");
            }

            if (showTime.ShowTiming < DateTime.UtcNow)
            {
                throw new InvalidBookingException("Cannot book a showtime that has already passed.");
            }

            var customer = await _customerRepository.GetByEmailAsync(dto.CustomerEmail);

            if (customer == null)
            {
                customer = new Customer
                {
                    Name = dto.CustomerName,
                    Email = dto.CustomerEmail,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                await _customerRepository.AddAsync(customer);
                await _customerRepository.SaveChangesAsync();
            }

            var booking = new Booking
            {
                CustomerId = customer.Id,
                ShowTimeId = dto.ShowTimeId,
                BookingDate = DateTime.UtcNow,
                Status = BookingStatus.Pending,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _bookingRepository.AddAsync(booking);
            await _bookingRepository.SaveChangesAsync();

            return booking;
        }

        public async Task<Booking> CancelAsync(int id)
        {
            var booking = await _bookingRepository.GetByIdAsync(id);

            if (booking == null)
            {
                throw new BookingNotFoundException($"Booking with Id {id} was not found.");
            }

            if (booking.Status == BookingStatus.Cancelled)
            {
                throw new InvalidBookingException("This booking is already cancelled.");
            }

            booking.Status = BookingStatus.Cancelled;
            booking.UpdatedAt = DateTime.UtcNow;

            _bookingRepository.Update(booking);
            await _bookingRepository.SaveChangesAsync();

            return booking;
        }

        public async Task<Booking> ConfirmAsync(int id)
        {
            var booking = await _bookingRepository.GetByIdAsync(id);

            if (booking == null)
            {
                throw new BookingNotFoundException($"Booking with Id {id} was not found.");
            }

            if (booking.Status == BookingStatus.Cancelled)
            {
                throw new InvalidBookingException("Cannot confirm a cancelled booking.");
            }

            if (booking.Status == BookingStatus.Confirmed)
            {
                throw new InvalidBookingException("This booking is already confirmed.");
            }

            booking.Status = BookingStatus.Confirmed;
            booking.UpdatedAt = DateTime.UtcNow;

            _bookingRepository.Update(booking);
            await _bookingRepository.SaveChangesAsync();

            return booking;
        }

        public async Task<List<Booking>> GetFilteredAsync(BookingQueryParameters parameters)
        {
            return await _bookingRepository.GetFilteredAsync(parameters);
        }
    }
}
