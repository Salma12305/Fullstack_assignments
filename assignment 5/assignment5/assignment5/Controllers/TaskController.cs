using assignment5.Models;
using assignment5.Services;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
namespace assignment5.Controllers
{
    [ApiController]
    [Route("/api/tasks")]
    public class TaskController:ControllerBase
    {
        private readonly ITaskService _taskService;
        public TaskController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        [HttpGet]
        public IActionResult GetAll([FromQuery] TaskFilterParams param)
        {
            var result = _taskService.GetAll(param);
            return Ok(result);
        }

        [HttpPost]
        public IActionResult CreateTask([FromBody] Tasks task)
        {
            var created = _taskService.CreateTask(task);
            return Ok(created);
        }
    }
}
