using toDoAppAsp.Models;

namespace toDoAppAsp.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByUsernameAsync(string username);
    Task AddUserAsync(User user);
    Task SaveChangesAsync();
}
