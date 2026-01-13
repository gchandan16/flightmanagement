using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UserService.DTO;
using UserService.Models;
using UserService.Services;

namespace UserService.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserServices _userService;
        public UserController(IUserServices userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public IActionResult Users()
        {
            return Ok("GetUsers working");
        }

        [HttpPost]
        public IActionResult CreateUsers([FromBody] UserDto user)
        {
            return Ok("CreateUsers working");
        }

        [HttpPut("{id}")]
        public IActionResult UpdateUsers(int id, UserDto user)
        {
            return Ok("UpdateUsers working");
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteUsers(int id)
        {
            return Ok("DeleteUsers working");
        }
    }
}
