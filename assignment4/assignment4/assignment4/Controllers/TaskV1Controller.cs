using Asp.Versioning;
using assignment4.Services;
using Microsoft.AspNetCore.Mvc;
using assignment4.Models;

namespace assignment4.Controllers
{

    [ApiController]
    [ApiVersion("1.0", Deprecated = true)]
    [Route("/api/v{version:apiVersion}/product")]
    public class TaskV1Controller:ControllerBase
    {
        private readonly ITaskv1Services _taskv1Services;

        public TaskV1Controller(ITaskv1Services taskv1Services)
        {
            _taskv1Services = taskv1Services;
        }

        [HttpGet]
        public IActionResult GetProducts()
        {
            var products = _taskv1Services.GetAll();
            return Ok(products);
        }
        [HttpGet("{id}")]
        public IActionResult GetProductById(int id)
        {
            var product = _taskv1Services.GetById(id);
            if (product == null)
            {
                return NotFound();
            }
            return Ok(product);
        }

        [HttpPost]
        public IActionResult CreateProduct(TaskV1 product)
        {
            _taskv1Services.Add(product);
            return CreatedAtAction(nameof(GetProductById), new { id = product.Id }, product);
        }
    }
}
