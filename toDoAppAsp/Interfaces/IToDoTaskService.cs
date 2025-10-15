using toDoAppAsp.Models;
using toDoAppAsp.Services;

namespace toDoAppAsp.Interfaces;

public interface IToDoTaskService
{
    Task<IEnumerable<ToDoTask>> GetTasksAsync(int userId, GetTasksOptions options);
    Task<ToDoTask?> GetTaskAsync(int taskId);
    Task<int> GetMaxPageCountAsync(int userId, GetTasksOptions options);
    Task<ToDoTask> CreateTaskAsync(ToDoTask task);
    Task UpdateTaskAsync(ToDoTask task);
    Task RemoveTaskAsync(int taskId);
}
