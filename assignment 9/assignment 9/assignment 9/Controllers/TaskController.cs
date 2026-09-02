using assignment_9.DTOs;
using assignment_9.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace assignment_9.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/tasks")]
    public class TaskController : ControllerBase
    {
        private readonly ITaskService _taskService;

        public TaskController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var userId = GetUserId();
            if (userId is null) return Unauthorized();

            var tasks = await _taskService.GetAllForUser(userId.Value);
            return Ok(tasks);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateTaskRequest req)
        {
            var userId = GetUserId();
            if (userId is null) return Unauthorized();

            var task = await _taskService.CreateTask(req, userId.Value);
            return Created($"/api/tasks/{task.Id}", task);
        }

        private int? GetUserId()
        {
            var idStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(idStr, out var id) ? id : null;
        }
    }
}