using MinimalNoteApp.Common;
using MinimalNoteApp.Dtos;

namespace MinimalNoteApp.Services
{
    public interface IAuthService
    {

        Task<ServiceResult<string>> LoginAsync(LoginDto dto);


    }
}
