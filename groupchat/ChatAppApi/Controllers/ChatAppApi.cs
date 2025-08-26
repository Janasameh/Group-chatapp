using Microsoft.AspNetCore.Mvc;
using ChatAppApi.Services;
using ChatAppApi.Models;

namespace ChatAppApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly UserService _userService;

        public UsersController(UserService userService)
        {
            _userService = userService;
        }

        [HttpPost("register")]
        public IActionResult Register(string username, string password)
        {
            var result = _userService.Register(username, password);
            if (!result) return BadRequest("Username already exists.");
            return Ok("User registered successfully.");
        }

        [HttpPost("login")]
        public IActionResult Login(string username, string password)
        {
            var result = _userService.Login(username, password);
            if (!result) return Unauthorized("Invalid credentials.");
            return Ok("Login successful.");
        }
    }
}