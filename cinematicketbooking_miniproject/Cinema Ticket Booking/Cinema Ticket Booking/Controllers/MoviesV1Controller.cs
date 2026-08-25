using Asp.Versioning;
using AutoMapper;
using Cinema_Ticket_Booking.DTOs;
using Cinema_Ticket_Booking.Models;
using Cinema_Ticket_Booking.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Cinema_Ticket_Booking.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/movies")]
    [ApiExplorerSettings(GroupName = "v1")]
    public class MoviesV1Controller : ControllerBase
    {
        private readonly IMovieService _movieService;
        private readonly IMapper _mapper;

        public MoviesV1Controller(IMovieService movieService, IMapper mapper)
        {
            _movieService = movieService;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<MovieDTOV1>>> GetAll([FromQuery] MovieQueryParameters parameters)
        {
            var pagedResult = await _movieService.GetPagedAsync(parameters);

            var result = new PagedResult<MovieDTOV1>
            {
                Data = _mapper.Map<List<MovieDTOV1>>(pagedResult.Data),
                Page = pagedResult.Page,
                PageSize = pagedResult.PageSize,
                TotalCount = pagedResult.TotalCount
            };

            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MovieDTOV1>> GetById(int id)
        {
            var movie = await _movieService.GetByIdAsync(id);
            return Ok(_mapper.Map<MovieDTOV1>(movie));
        }

        [HttpPost]
        public async Task<ActionResult<MovieDTOV1>> Create(CreateMovieDTO dto)
        {
            var movie = await _movieService.CreateAsync(dto);
            var result = _mapper.Map<MovieDTOV1>(movie);
            return CreatedAtAction(nameof(GetById), new { id = result.Id, version = "1.0" }, result);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<MovieDTOV1>> Update(int id, UpdateMovieDTO dto)
        {
            var movie = await _movieService.UpdateAsync(id, dto);
            return Ok(_mapper.Map<MovieDTOV1        >(movie));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _movieService.DeleteAsync(id);
            return NoContent();
        }
    }
}