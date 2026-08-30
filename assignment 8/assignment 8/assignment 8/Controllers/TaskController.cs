using assignment_8.DTOs;
using assignment_8.Services;
using Microsoft.AspNetCore.Mvc;



namespace assignment_8.Controllers
{
    [ApiController]
    [Route("/api/task")]
    public class TaskController : ControllerBase
    {
        private ITaskServices _taskServices;

        public TaskController(ITaskServices taskServices)
        {
            _taskServices = taskServices;
        }

        [HttpPost]
        public async Task<ActionResult> CreateTask(CreateTaskRequest request)
        {
            var task = await _taskServices.CreateTask(request);
            return Created($"/api/task/{task.Id}", task);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult> GetTaskById(int id)
        {
            var data = await _taskServices.GetTaskById(id);
            if (data == null) return NotFound();

            return Ok(new
            {
                Id = data.Id,
                Title = data.Title,
                Description = data.Description,
                UserId = data.UserId,
                Name = data.User?.Name,
                DueDate = data.DueDate,
                IsCompleted = data.IsCompleted
            });
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateTask(int id, UpdateTaskRequest request)
        {
            var updated = await _taskServices.UpdateTask(id, request);
            if (updated == null) return NotFound();

            return Ok(new
            {
                Id = updated.Id,
                Title = updated.Title,
                Description = updated.Description,
                UserId = updated.UserId,
                DueDate = updated.DueDate,
                IsCompleted = updated.IsCompleted
            });
        }
    }
}