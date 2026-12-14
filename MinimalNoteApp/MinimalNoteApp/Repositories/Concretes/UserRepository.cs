using Microsoft.EntityFrameworkCore;
using MinimalNoteApp.Datas;
using MinimalNoteApp.Models;
using MinimalNoteApp.Repositories.Interfaces;

namespace MinimalNoteApp.Repositories.Concretes
{
    public class UserRepository : IUserRepository
    {
        private readonly NoteDbContext _noteDbContext;

        public UserRepository(NoteDbContext noteDbContext)
        {
            _noteDbContext = noteDbContext;
        }

        public async Task AddAsync(User user)
        {
            await _noteDbContext.Users.AddAsync(user);
            await _noteDbContext.SaveChangesAsync();
        }

        public async Task<bool> ExistsByUsernameAsync(string username) =>

          await _noteDbContext.Users.AnyAsync(u => u.UserName == username);


        public async Task<List<User>> GetAllUsersAsync() =>

           await _noteDbContext.Users.Include(u => u.Notes).ToListAsync();
        

        public Task<User> GetByUsernameAsync(string username) =>


             _noteDbContext.Users.Include(u => u.Notes).FirstOrDefaultAsync(u => u.UserName == username);



        public async Task<User> GetUserByIdAsync(int id) =>

          await _noteDbContext.Users.Include(u => u.Notes).FirstOrDefaultAsync(u => u.Id == id);
    
        
    }
}
