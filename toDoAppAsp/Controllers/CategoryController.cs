using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using toDoAppAsp.Interfaces;

namespace toDoAppAsp.Controllers;

[ApiController]
[Route("[controller]")]
public class CategoryController(ICategoryService service) : Controller
{
    [Authorize]
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var categories = await service.GetCategoriesAsync();
        return Ok(categories);
    }
}
