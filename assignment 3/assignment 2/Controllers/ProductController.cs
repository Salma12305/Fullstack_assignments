using Microsoft.AspNetCore.Mvc;
using assignment_2.Models;
using assignment_2.Services;

namespace assignment_2.Controllers
{
    [ApiController]
    [Route("api/products")]
    public class ProductController : ControllerBase
    {
        private IProductService _productService;

        public ProductController(IProductService productService)
        {
            this._productService = productService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_productService.getallproducts());
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var product = _productService.getproductbyid(id);

            return Ok(product);
        }

        [HttpPost]
        public IActionResult Create([FromBody] Product product)
        {
           _productService.AddProduct(product);


            return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Product product)
        {
           _productService.UpdateProduct(id, product);


            return Ok(_productService.getproductbyid(id));
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _productService.DeleteProduct(id);


            return NoContent();
        }

       
        [HttpPatch("{id}")]
        public IActionResult UpdateName(int id, [FromBody] Product product)
        {
            if (string.IsNullOrWhiteSpace(product?.Name))
                return BadRequest("Name is required.");

            _productService.updatename(id, product.Name);

            return Ok(_productService.getproductbyid(id));
        }
    }
}