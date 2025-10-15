using toDoAppAsp.Models;

namespace toDoAppAsp.Interfaces;

public interface IAuthService
{
    Task RegisterAsync(User dto);
    Task<string> LoginAsync(User dto);

}
