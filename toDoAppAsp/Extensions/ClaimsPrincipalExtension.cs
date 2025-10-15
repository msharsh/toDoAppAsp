using System.Security.Claims;
using toDoAppAsp.Models;

namespace toDoAppAsp.Extensions;

public static class ClaimsPrincipalExtension
{
    public static bool TryGetUserId(this ClaimsPrincipal user, out int userId)
    {
        var userIdString = user.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userIdString is null)
        {
            userId = 0;
            return false;
        }

        if (int.TryParse(userIdString, out userId))
        {
            return true;
        }

        userId = 0;
        return false;
    }
}
