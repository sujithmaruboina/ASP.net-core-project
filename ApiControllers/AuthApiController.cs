using Microsoft.AspNetCore.Mvc;
using StudentManagement.DTOs;
using StudentManagement.Services.Interfaces;

namespace StudentManagement.ApiControllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthApiController(IAuthService authService) : ControllerBase
    {
        /// <summary>Register a new user</summary>
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var result = await authService.RegisterAsync(dto);
            return StatusCode(result.StatusCode, result);
        }

        /// <summary>Login and receive JWT token</summary>
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var result = await authService.LoginAsync(dto);
            return StatusCode(result.StatusCode, result);
        }
    }
}