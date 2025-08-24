using APIProject.DTOs;
using APIProject.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace APIProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
   
    public class TokenController : ControllerBase
    {
        private readonly IToken _tokenService;
        private readonly IUser _userService;

        public TokenController(IUser userService, IToken tokenService)
        {
            _userService = userService;
            _tokenService = tokenService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
           
            var user = await _userService.GetByUsernameAsync(loginDto.Username);
            if (user == null) return Unauthorized("Invalid username");

            if (user.Password != loginDto.Password)
                return Unauthorized("Invalid password");

            var token = _tokenService.GenerateToken(user);

            return Ok(new
            {
                token,
                username = user.Username,
                role = user.Role
            });
        }
    }
}
