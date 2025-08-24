using APIProject.DTOs;
using APIProject.Models;
using APIProject.Models.APIProject.Models;
using APIProject.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace APIProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly UserService _userService;

        public UserController(UserService userService)
        {
            _userService = userService;
        }

      
        [HttpGet]
        public async Task<ActionResult<IEnumerable<User>>> GetUsers()
        {
            var users = await _userService.GetAllAsync();
            return Ok(users);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<User>> GetUser(string id)
        {
            var user = await _userService.GetByIdAsync(id);
            if (user == null) return NotFound();
            return Ok(user);
        }

        [HttpPost]
        public async Task<ActionResult> CreateUser([FromBody] UserDto dto)
        {
            var user = new User
            {
                Username = dto.Username,
                Email = dto.Email,
                Password = dto.Password, 
                IsActive = dto.IsActive,
                Role = dto.Role
            };

            var newUser = await _userService.AddAsync(user); 
            return Ok(newUser); 
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateUser(string id, [FromBody] UserDto dto)
        {
            var user = await _userService.GetByIdAsync(id);
            if (user == null) return NotFound();

            user.Username = dto.Username;
            user.Email = dto.Email;
            user.Password = dto.Password;
            user.IsActive = dto.IsActive;
            user.Role = dto.Role;

            await _userService.UpdateAsync(user);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteUser(string id)
        {
            var user = await _userService.GetByIdAsync(id);
            if (user == null) return NotFound();

            await _userService.DeleteAsync(id);
            return NoContent();
        }
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<UserDto>>> SearchByName([FromQuery] string name)
        {
            var users = await _userService.SearchByNameAsync(name);

            if (!users.Any())
                return NotFound(new { Message = "No users found with the given name." });

            var dtos = users.Select(u => new UserDto
            {
                Username = u.Username,
                Email = u.Email,
                Password = u.Password,
                IsActive = u.IsActive,
                Role = u.Role
            });

            return Ok(dtos);
        }
        [HttpGet("count")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<int>> GetUserCount()
        {
            var count = await _userService.CountAsync();
            return Ok(count);
        }
    }
}
