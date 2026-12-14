using Microsoft.EntityFrameworkCore;
using MinimalNoteApp.Datas;
using MinimalNoteApp.Models;
using MinimalNoteApp.Repositories.Interfaces;

namespace MinimalNoteApp.Repositories.Concretes
{
    public class NoteRepository : INoteRepository

    {

        private readonly NoteDbContext _context;
        public NoteRepository( NoteDbContext context )
        {
            _context = context;

        }



        public async Task AddAsync(Note note)
        {
            await _context.Notes.AddAsync(note);
            await _context.SaveChangesAsync();
        }

        public async  Task DeleteAsync(Note note)
        {
           _context.Notes.Remove(note);
            await _context.SaveChangesAsync();

        }

        public async Task<IEnumerable<Note>> GetAllNotesAsync()
        {
          return await _context.Notes.ToListAsync();

        }

        public async Task<Note> GetNoteByIdAsync(int id)
        {
           return await _context.Notes.FindAsync(id);
        }

        public async Task<bool> NoteExistsAsync(int id)
        {
            return await _context.Notes.AnyAsync(n => n.Id == id);
        }

        public async Task UpdateAsync(Note note)
        {
            _context.Notes.Update(note);
            await _context.SaveChangesAsync();
        }
    }
}
