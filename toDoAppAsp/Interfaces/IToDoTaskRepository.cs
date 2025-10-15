using toDoAppAsp.Models;
using toDoAppAsp.Services;

namespace toDoAppAsp.Interfaces;

public interface IToDoTaskRepository
{
    Task<IEnumerable<ToDoTask>> GetTasksAsync(int userID, GetTasksOptions options);
    Task<int> GetTasksCountAsync(int userId, GetTasksOptions options);
    Task<ToDoTask?> GetTaskAsync(int id);
    Task AddTaskAsync(ToDoTask task);
    void UpdateTask(ToDoTask task);
    void RemoveTask(ToDoTask task);
    Task SaveChangesAsync();
}
