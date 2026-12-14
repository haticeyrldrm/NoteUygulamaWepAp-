using MinimalNoteApp.Common;
using MinimalNoteApp.Dtos;

namespace MinimalNoteApp.Services.Repositories
{
    public interface INoteService
    {

        Task<ServiceResult<List<ResultNoteDto>>> GetAllNoteAsync();

        Task<ServiceResult<ResultNoteDto>> GetNoteByIdAsync(int id);
        Task<ServiceResult<ResultNoteDto>> CreateNoteAsync(CreateNotDto dto);
        Task<ServiceResult<ResultNoteDto>> UpdateNoteAsync(int id ,CreateNotDto dto);

        Task<ServiceResult<bool>> DeleteNoteAsync(int id);

    }
}
