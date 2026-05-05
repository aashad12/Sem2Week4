using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sem2Week4.Dto.Request;
using Sem2Week4.Services.Interfaces;


namespace Sem2Week4.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(IAuthService authService) : ControllerBase
    {
        [HttpPost("register")]
        public async Task<IActionResult> RegisterUser(RegisterUserDto userDto)
        {
            var response = await authService.RegisterUserAsync(userDto);
            if (response.Success)
            {
                return Ok(response);
            }
            return BadRequest(response);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto loginDto)
        {
            var loginResponse = await authService.Login(loginDto);
            if (loginResponse.Success)
            {
                return Ok(loginResponse);
            }
            return Unauthorized(loginResponse);
        }
    }
}
