using Microsoft.AspNetCore.Mvc;
using toDoAppAsp.Interfaces;
using toDoAppAsp.Models;
using toDoAppAsp.Services;

namespace toDoAppAsp.Controllers;

[ApiController]
[Route("[controller]")]
public class AuthController(IAuthService service) : Controller
{
    [HttpPost("register")]
    public async Task<IActionResult> Register(User user)
    {
        try
        {
            await service.RegisterAsync(user);
            return Ok();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(User user)
    {
        try
        {
            var token = await service.LoginAsync(user);
            return Ok(new { token });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(ex.Message);
        }
    }
}
