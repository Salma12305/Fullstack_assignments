using assignment_10.DTOs;
using assignment_10.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace assignment_10.Controllers
{
    [ApiController]
    [Route("api/user")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequest req)
        {
            var success = await _userService.CreateUser(req);

            if (!success)
                return Conflict(new { message = "Email already in use." });

            return Ok(new { message = "Registration successful." });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest req)
        {
            var token = await _userService.Login(req);

            if (token is null)
                return Unauthorized(new { message = "Invalid credentials." });

            return Ok(new { token });
        }
    }
}