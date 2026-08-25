using AutoMapper;
using Cinema_Ticket_Booking.DTOs;
using Cinema_Ticket_Booking.Models;
using Cinema_Ticket_Booking.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Cinema_Ticket_Booking.Controllers
{
    [ApiController]
    [Route("api/bookings")]
    public class BookingsController : ControllerBase
    {
        private readonly IBookingService _bookingService;
        private readonly IMapper _mapper;

        public BookingsController(IBookingService bookingService, IMapper mapper)
        {
            _bookingService = bookingService;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<List<BookingDTO>>> GetAll([FromQuery] BookingQueryParameters parameters)
        {
            var bookings = await _bookingService.GetFilteredAsync(parameters);
            return Ok(_mapper.Map<List<BookingDTO>>(bookings));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BookingDTO>> GetById(int id)
        {
            var booking = await _bookingService.GetByIdAsync(id);
            return Ok(_mapper.Map<BookingDTO>(booking));
        }

        [HttpGet("customer/{customerId}")]
        public async Task<ActionResult<List<BookingDTO>>> GetByCustomer(int customerId)
        {
            var bookings = await _bookingService.GetByCustomerIdAsync(customerId);
            return Ok(_mapper.Map<List<BookingDTO>>(bookings));
        }

        [HttpGet("showtime/{showTimeId}")]
        public async Task<ActionResult<List<BookingDTO>>> GetByShowTime(int showTimeId)
        {
            var bookings = await _bookingService.GetByShowTimeIdAsync(showTimeId);
            return Ok(_mapper.Map<List<BookingDTO>>(bookings));
        }

        [HttpPost]
        public async Task<ActionResult<BookingDTO>> Create(CreateBookingDTO dto)
        {
            var booking = await _bookingService.CreateAsync(dto);
            var result = _mapper.Map<BookingDTO>(booking);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPost("cancel/{id}")]
        public async Task<ActionResult<BookingDTO>> Cancel(int id)
        {
            var booking = await _bookingService.CancelAsync(id);
            return Ok(_mapper.Map<BookingDTO>(booking));
        }

        [HttpPost("confirm/{id}")]
        public async Task<ActionResult<BookingDTO>> Confirm(int id)
        {
            var booking = await _bookingService.ConfirmAsync(id);
            return Ok(_mapper.Map<BookingDTO>(booking));
        }
    }
}