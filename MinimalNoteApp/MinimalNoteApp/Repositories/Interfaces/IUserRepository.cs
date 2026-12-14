using MinimalNoteApp.Models;

namespace MinimalNoteApp.Repositories.Interfaces
{
    public interface IUserRepository
    {
        Task<User> GetUserByIdAsync(int id);
        Task<List<User>> GetAllUsersAsync();
        Task<User> GetByUsernameAsync(string username);
        Task AddAsync(User user);
        Task<bool> ExistsByUsernameAsync(string username);




    }
}
