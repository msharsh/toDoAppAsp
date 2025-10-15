using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using toDoAppAsp.Data;
using toDoAppAsp.Interfaces;
using toDoAppAsp.Models;

namespace toDoAppAsp.Repositories
{
    public class UserRepository(ToDoAppDbContext context) : IUserRepository
    {
        public async Task<User?> GetByUsernameAsync(string username) => await context.Users.FirstOrDefaultAsync(u => u.Username == username);

        public async Task AddUserAsync(User user) => await context.Users.AddAsync(user);

        public async Task SaveChangesAsync() => await context.SaveChangesAsync();
    }
}
