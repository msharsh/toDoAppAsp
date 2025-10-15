using Microsoft.EntityFrameworkCore;
using toDoAppAsp.Models;

namespace toDoAppAsp.Data;

public class ToDoAppDbContext(DbContextOptions<ToDoAppDbContext> options) : DbContext(options)
{
    public DbSet<ToDoTask> ToDoTasks { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<User> Users { get; set; }
}
