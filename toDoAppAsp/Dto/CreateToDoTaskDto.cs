using System.ComponentModel.DataAnnotations;
using toDoAppAsp.Models;

namespace toDoAppAsp.Dto;

public class CreateToDoTaskDto
{
    [Required]
    public string Name { get; set; } = string.Empty;
    public int? CategoryId { get; set; }

    public ToDoTask ToModel(int userId)
    {
        return new ToDoTask
        {
            Id = 0,
            Name = Name,
            Completed = false,
            CategoryId = CategoryId,
            UserId = userId
        };
    }
}
