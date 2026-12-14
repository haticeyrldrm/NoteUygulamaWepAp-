using MinimalNoteApp.Common;
using MinimalNoteApp.Dtos;

namespace MinimalNoteApp.Services.Repositories
{
    public interface IUserService
    {
        Task<ServiceResult<ResultUserDto>> CreateUserAsync(CreateUserDto dto);

        Task<ServiceResult<ResultUserDto>> GetUserByIdAsync(int id);
        Task<ServiceResult<List<ResultUserDto>>> GetAllUsersAsync();



    }
}
