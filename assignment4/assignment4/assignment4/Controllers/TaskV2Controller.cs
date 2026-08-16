using Asp.Versioning;
using assignment4.Models;
using assignment4.Services;
using Microsoft.AspNetCore.Mvc;

namespace assignment4.Controllers
{

    [ApiController]
    [ApiVersion("2.0")]
    [Route("/api/{version:apiVersion}/product")]
    public class TaskV2Controller : ControllerBase
    {
        private readonly Taskv2Services _taskv2Services;

        public TaskV2Controller(Taskv2Services taskv2Services)
        {
            _taskv2Services = taskv2Services;
        }

        [HttpGet]
        public IActionResult GetProducts()
        {
            var products = _taskv2Services.GetAll();
            return Ok(products);
        }
        [HttpGet("{id}")]
        public IActionResult GetProductById(int id)
        {
            var product = _taskv2Services.Get(id);
            if (product == null)
            {
                return NotFound();
            }
            return Ok(product);
        }

        [HttpPost]
        public IActionResult CreateProduct(TaskV2 product)
        {
            _taskv2Services.Add(product);
            return CreatedAtAction(nameof(GetProductById), new { id = product.Id }, product);
        }
    }
}
