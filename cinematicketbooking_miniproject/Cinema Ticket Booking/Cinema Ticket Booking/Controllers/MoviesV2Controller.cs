using Asp.Versioning;
using AutoMapper;
using Cinema_Ticket_Booking.DTOs;
using Cinema_Ticket_Booking.Models;
using Cinema_Ticket_Booking.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Cinema_Ticket_Booking.Controllers
{
    [ApiController]
    [ApiVersion("2.0")]
    [Route("api/v{version:apiVersion}/movies")]
    [ApiExplorerSettings(GroupName = "v2")]
    public class MoviesV2Controller : ControllerBase
    {
        private readonly IMovieService _movieService;
        private readonly IMapper _mapper;

        public MoviesV2Controller(IMovieService movieService, IMapper mapper)
        {
            _movieService = movieService;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<MovieDTOV2>>> GetAll([FromQuery] MovieQueryParameters parameters)
        {
            var pagedResult = await _movieService.GetPagedAsync(parameters);

            var result = new PagedResult<MovieDTOV2>
            {
                Data = _mapper.Map<List<MovieDTOV2>>(pagedResult.Data),
                Page = pagedResult.Page,
                PageSize = pagedResult.PageSize,
                TotalCount = pagedResult.TotalCount
            };

            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MovieDTOV2>> GetById(int id)
        {
            var movie = await _movieService.GetByIdAsync(id);
            return Ok(_mapper.Map<MovieDTOV2>(movie));
        }

        [HttpPost]
        public async Task<ActionResult<MovieDTOV2>> Create(CreateMovieDTO dto)
        {
            var movie = await _movieService.CreateAsync(dto);
            var result = _mapper.Map<MovieDTOV2>(movie);
            return CreatedAtAction(nameof(GetById), new { id = result.Id, version = "2.0" }, result);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<MovieDTOV2>> Update(int id, UpdateMovieDTO dto)
        {
            var movie = await _movieService.UpdateAsync(id, dto);
            return Ok(_mapper.Map<MovieDTOV2>(movie));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _movieService.DeleteAsync(id);
            return NoContent();
        }
    }
}