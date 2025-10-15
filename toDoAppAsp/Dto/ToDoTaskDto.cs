using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using toDoAppAsp.Models;

namespace toDoAppAsp.Dto;

public class ToDoTaskDto
{
    public int Id { get; set; }
    [Required]
    public string Name { get; set; } = string.Empty;
    public bool Completed { get; set; }
    public int? CategoryId { get; set; }
    public Category? Category { get; set; }

    public ToDoTask ToEntity(int userId)
    {
        return new ToDoTask
        {
            Id = Id,
            Name = Name,
            Completed = Completed,
            CategoryId = CategoryId,
            UserId = userId
        };
    }
}
