using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using MinimalNoteApp.Common;
using MinimalNoteApp.Dtos;
using MinimalNoteApp.Services.Repositories;

namespace MinimalNoteApp.Controllers
{
    public class UserController
    {
        private readonly IUserService _userService;
        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser(CreateUserDto dto)
        {
            var result = await _userService.CreateUserAsync(dto);
            if (!result.Success)
            {
                return new BadRequestObjectResult(result.Errors);
            }

            return new OkObjectResult(result.Data);
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetUser(int id)
        {
            var result = await _userService.GetUserByIdAsync(id);
            if (!result.Success)
            {
                return new NotFoundObjectResult(result.Errors);
            }
            return new OkObjectResult(result.Data);



        }

        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            var result = await _userService.GetAllUsersAsync();
            if (!result.Success)
            {
                return new NotFoundObjectResult(result.Errors);
            }
            return new OkObjectResult(result.Data);
        }
    }
}
