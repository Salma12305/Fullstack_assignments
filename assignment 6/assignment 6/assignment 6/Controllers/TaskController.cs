using assignment_6.Models;
using assignment_6.Services;
using Microsoft.AspNetCore.Mvc;



namespace assignment_6.Controllers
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
        public async Task<ActionResult> CreateTask(TaskItem newTask)
        {
            return Created($"/api/task/{newTask.Id}", await _taskServices.CreateTask(newTask));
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
                Name = data.User.Name
            });
        }
    }
}
