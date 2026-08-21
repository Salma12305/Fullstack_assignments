using assignment_7.DTOs;
using assignment_7.Models;
using assignment_7.Services;
using Microsoft.AspNetCore.Mvc;

namespace assignment_7.Controllers
{
    [ApiController]
    [Route("/api/task")]
    public class TaskController : ControllerBase
    {
        private readonly ITaskServices _taskServices;

        public TaskController(ITaskServices taskServices)
        {
            _taskServices = taskServices;
        }

        [HttpPost]
        public async Task<ActionResult<TaskItemDto>> CreateTask([FromBody] CreateTaskRequest request)
        {
            var created = await _taskServices.CreateTask(request);
            return Created($"/api/task/{created.Id}", created);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TaskItemDto>> GetTaskById(int id)
        {
            var data = await _taskServices.GetTaskById(id);
            if (data == null) return NotFound();

            return Ok(data);
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<TaskItemDto>>> GetAll([FromQuery] TaskFilterParams filter)
        {
            var result = await _taskServices.GetAll(filter);
            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<TaskItemDto>> UpdateTask(int id, [FromBody] UpdateTaskRequest request)
        {
            var updated = await _taskServices.UpdateTask(id, request);
            if (updated == null) return NotFound();

            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteTask(int id)
        {
            var deleted = await _taskServices.DeleteTask(id);
            if (!deleted) return NotFound();

            return NoContent();
        }
    }
}