using toDoAppAsp.Dto;
using toDoAppAsp.Models;

namespace toDoAppAsp.Extensions;

public static class ToDoTaskExtension
{
    public static ToDoTaskDto ToEntity(this ToDoTask task)
    {
        return new ToDoTaskDto
        {
            Id = task.Id,
            Name = task.Name,
            Completed = task.Completed,
            CategoryId = task.CategoryId,
            Category = task.Category
        };
    }
}
