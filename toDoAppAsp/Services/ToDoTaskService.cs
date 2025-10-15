using toDoAppAsp.Interfaces;
using toDoAppAsp.Models;

namespace toDoAppAsp.Services;

public class ToDoTaskService(IToDoTaskRepository repository) : IToDoTaskService
{
    public async Task<IEnumerable<ToDoTask>> GetTasksAsync(int userId, GetTasksOptions options)
    {
        var tasks = await repository.GetTasksAsync(userId, options);

        return tasks;
    }

    public async Task<ToDoTask?> GetTaskAsync(int taskId) => await repository.GetTaskAsync(taskId);

    public async Task<int> GetMaxPageCountAsync(int userId, GetTasksOptions options)
    {
        int count = await repository.GetTasksCountAsync(userId, options);

        return (int)Math.Max(Math.Ceiling((double)count / options.PageSize), 1);
    }

    public async Task<ToDoTask> CreateTaskAsync(ToDoTask task)
    {
        await repository.AddTaskAsync(task);
        await repository.SaveChangesAsync();
        return task;
    }

    public async Task UpdateTaskAsync(ToDoTask task)
    {
        repository.UpdateTask(task);
        await repository.SaveChangesAsync();
    }

    public async Task RemoveTaskAsync(int taskId)
    {
        var task = await GetTaskAsync(taskId);
        if (task is not null)
        {
            repository.RemoveTask(task);
            await repository.SaveChangesAsync();
        }
    }
}
