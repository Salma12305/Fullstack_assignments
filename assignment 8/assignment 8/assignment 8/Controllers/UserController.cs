using assignment_8.Models;
using assignment_8.Services;
using Microsoft.AspNetCore.Mvc;

namespace assignment_8.Controllers
{
    [ApiController]
    [Route("/api/user")]
    public class UserController : ControllerBase
    {
        private IUserServices _userService;

        public UserController(IUserServices userService)
        {
            _userService = userService;
        }

        [HttpPost]
        public async Task<ActionResult> CreateUser(User user)
        {
            return Created($"/api/user/{user.Id}", await _userService.CreateUser(user));
        }

        [HttpGet]
        public async Task<ActionResult> GetAll()
        {
            return Ok(await _userService.GetAll());
        }


    }
}
