using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Cinema_Ticket_Booking.DTOs;
using Cinema_Ticket_Booking.Services.Interfaces;

namespace Cinema_Ticket_Booking.Controllers
{
    [ApiController]
    [Route("api/auditoriums")]
    public class AuditoriumsController : ControllerBase
    {
        private readonly IAuditoriumService _auditoriumService;
        private readonly IMapper _mapper;

        public AuditoriumsController(IAuditoriumService auditoriumService, IMapper mapper)
        {
            _auditoriumService = auditoriumService;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<List<AuditoriumDTO>>> GetAll()
        {
            var auditoriums = await _auditoriumService.GetAllAsync();
            return Ok(_mapper.Map<List<AuditoriumDTO>>(auditoriums));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AuditoriumDTO>> GetById(int id)
        {
            var auditorium = await _auditoriumService.GetByIdAsync(id);
            return Ok(_mapper.Map<AuditoriumDTO>(auditorium));
        }

        [HttpPost]
        public async Task<ActionResult<AuditoriumDTO>> Create(CreateAuditoriumDTO dto)
        {
            var auditorium = await _auditoriumService.CreateAsync(dto);
            var result = _mapper.Map<AuditoriumDTO>(auditorium);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<AuditoriumDTO>> Update(int id, UpdateAuditoriumDTO dto)
        {
            var auditorium = await _auditoriumService.UpdateAsync(id, dto);
            return Ok(_mapper.Map<AuditoriumDTO>(auditorium));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _auditoriumService.DeleteAsync(id);
            return NoContent();
        }
    }
}