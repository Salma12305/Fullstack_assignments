using assignment_10.DTOs;
using assignment_10.helper;
using assignment_10.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace assignment_10.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/tasks")]
    public class TaskController : ControllerBase
    {
        private readonly ITaskService _taskService;
        private readonly IAuthorizationService _authz;

        public TaskController(ITaskService taskService, IAuthorizationService authz)
        {
            _taskService = taskService;
            _authz = authz;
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

        [HttpPut("{id}")]
        [Authorize(Policy = "CanManageTasks")]
        public async Task<IActionResult> Update(int id, UpdateTaskRequest req)
        {
            var task = await _taskService.GetById(id);
            if (task is null) return NotFound();

            var result = await _authz.AuthorizeAsync(User, task, Operations.Update);
            if (!result.Succeeded) return Forbid();

            await _taskService.UpdateTask(task, req);
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = "CanManageTasks")]
        public async Task<IActionResult> Delete(int id)
        {
            var task = await _taskService.GetById(id);
            if (task is null) return NotFound();

            var result = await _authz.AuthorizeAsync(User, task, Operations.Delete);
            if (!result.Succeeded) return Forbid();

            await _taskService.DeleteTask(task);
            return NoContent();
        }

        private int? GetUserId()
        {
            var idStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(idStr, out var id) ? id : null;
        }
    }
}