using System.ComponentModel.DataAnnotations;

namespace toDoAppAsp.Models;

public class ToDoTask
{
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = null!;

    public bool Completed { get; set; }

    public int? CategoryId { get; set; }

    public Category? Category { get; set; }

    public int UserId { get; set; }

    public User User { get; set; } = null!;
}
