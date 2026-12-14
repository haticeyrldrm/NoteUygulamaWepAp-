using MinimalNoteApp.Models;

namespace MinimalNoteApp.Repositories.Interfaces
{
    public interface INoteRepository
    {
       Task<IEnumerable<Note>> GetAllNotesAsync();
        Task<Note> GetNoteByIdAsync(int id);
        Task AddAsync(Note note);
        Task UpdateAsync(Note note);
        Task DeleteAsync(Note note);
        Task<bool> NoteExistsAsync(int id);



    }
}
