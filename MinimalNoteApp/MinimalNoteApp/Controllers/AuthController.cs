using Microsoft.AspNetCore.Mvc;
using MinimalNoteApp.Dtos;
using MinimalNoteApp.Services;

namespace MinimalNoteApp.Controllers
{
    public class AuthController: ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;

        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var result = await _authService.LoginAsync(dto);

            if (!result.Success)
            {
                return BadRequest(result.Errors);
            }
            return Ok(new {token = result.Data});

        }


    }
}
