using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Cinema_Ticket_Booking.DTOs;
using Cinema_Ticket_Booking.Services.Interfaces;

namespace Cinema_Ticket_Booking.Controllers
{
    [ApiController]
    [Route("api/showtimes")]
    public class ShowTimesController : ControllerBase
    {
        private readonly IShowTimeService _showTimeService;
        private readonly IMapper _mapper;

        public ShowTimesController(IShowTimeService showTimeService, IMapper mapper)
        {
            _showTimeService = showTimeService;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<List<ShowTimeDTO>>> GetAll()
        {
            var showTimes = await _showTimeService.GetAllAsync();
            return Ok(_mapper.Map<List<ShowTimeDTO>>(showTimes));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ShowTimeDTO>> GetById(int id)
        {
            var showTime = await _showTimeService.GetByIdAsync(id);
            return Ok(_mapper.Map<ShowTimeDTO>(showTime));
        }

        [HttpGet("by-auditorium/{auditoriumId}")]
        public async Task<ActionResult<List<ShowTimeDTO>>> GetByAuditorium(int auditoriumId, [FromQuery] DateTime? date)
        {
            var showTimes = await _showTimeService.GetByAuditoriumAsync(auditoriumId, date);
            return Ok(_mapper.Map<List<ShowTimeDTO>>(showTimes));
        }

        [HttpPost]
        public async Task<ActionResult<ShowTimeDTO>> Create(CreateShowTimeDTO dto)
        {
            var showTime = await _showTimeService.CreateAsync(dto);
            var result = _mapper.Map<ShowTimeDTO>(showTime);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ShowTimeDTO>> Update(int id, UpdateShowTimeDTO dto)
        {
            var showTime = await _showTimeService.UpdateAsync(id, dto);
            return Ok(_mapper.Map<ShowTimeDTO>(showTime));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _showTimeService.DeleteAsync(id);
            return NoContent();
        }
    }
}