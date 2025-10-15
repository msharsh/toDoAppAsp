using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace toDoAppAsp.Models;

public class User
{
    public int Id { get; set; }

    [Required]
    public string Username { get; set; } = null!;

    [Required]
    public string Password { get; set; } = null!;
}
