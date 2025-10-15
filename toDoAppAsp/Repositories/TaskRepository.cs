using Microsoft.EntityFrameworkCore;
using toDoAppAsp.Data;
using toDoAppAsp.Interfaces;
using toDoAppAsp.Models;
using toDoAppAsp.Services;

namespace toDoAppAsp.Repositories;

public class TaskRepository(ToDoAppDbContext context) : IToDoTaskRepository
{
    public async Task<IEnumerable<ToDoTask>> GetTasksAsync(int userId, GetTasksOptions options)
    {
        var tasks = context.ToDoTasks.Where(t => t.UserId == userId);

        if (options.CategoryIds is not null && options.CategoryIds.Count != 0)
            tasks = tasks.Where(t =>
            (t.CategoryId.HasValue && options.CategoryIds.Contains(t.CategoryId.Value)) ||
            (!t.CategoryId.HasValue && options.IncludeNoCategory));
        else if (options.IncludeNoCategory)
        {
            tasks = tasks.Where(t => !t.CategoryId.HasValue);
        }
        else
        {
            return [];
        }

        if (!string.IsNullOrWhiteSpace(options.TextSearch))
            tasks = tasks.Where(t => t.Name.Contains(options.TextSearch));

        return await tasks
            .OrderByDescending(t => t.Id)
            .Skip((options.Page - 1) * options.PageSize)
            .Take(options.PageSize)
            .Include(t => t.Category)
            .ToListAsync();
    }

    public async Task<int> GetTasksCountAsync(int userId, GetTasksOptions options)
    {
        var tasks = context.ToDoTasks.Where(t => t.UserId == userId);

        if (options.CategoryIds is not null && options.CategoryIds.Count != 0)
            tasks = tasks.Where(t =>
            (t.CategoryId.HasValue && options.CategoryIds.Contains(t.CategoryId.Value)) ||
            (!t.CategoryId.HasValue && options.IncludeNoCategory));
        else if (options.IncludeNoCategory)
        {
            tasks = tasks.Where(t => !t.CategoryId.HasValue);
        }
        else
        {
            return 0;
        }

        if (!string.IsNullOrWhiteSpace(options.TextSearch))
            tasks = tasks.Where(t => t.Name.Contains(options.TextSearch));

        return await tasks.CountAsync();
    }

    public async Task<ToDoTask?> GetTaskAsync(int id) => await context.ToDoTasks.FindAsync(id);

    public async Task AddTaskAsync(ToDoTask task) => await context.AddAsync(task);

    public void UpdateTask(ToDoTask task) => context.ToDoTasks.Update(task);
    public void RemoveTask(ToDoTask task) => context.ToDoTasks.Remove(task);

    public async Task SaveChangesAsync() => await context.SaveChangesAsync();
}
