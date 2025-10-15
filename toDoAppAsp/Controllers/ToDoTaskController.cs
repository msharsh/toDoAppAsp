using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using toDoAppAsp.Dto;
using toDoAppAsp.Extensions;
using toDoAppAsp.Interfaces;
using toDoAppAsp.Services;

namespace toDoAppAsp.Controllers;

[ApiController]
[Route("[controller]")]
public class ToDoTaskController(IToDoTaskService service) : Controller
{
    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Get(
        [FromQuery] int page = 1, 
        [FromQuery] int pageSize = 10, 
        [FromQuery] List<int>? categoryIds = null, 
        [FromQuery] bool includeNoCategory = false, 
        [FromQuery] string? search = null
    )
    {
        var options = new GetTasksOptions
        {
            Page = page,
            PageSize = pageSize,
            CategoryIds = categoryIds,
            IncludeNoCategory = includeNoCategory,
            TextSearch = search
        };

        User.TryGetUserId(out int userId);

        if (userId == default)
            return BadRequest();

        var tasks = await service.GetTasksAsync(userId, options);
        int maxPages = await service.GetMaxPageCountAsync(userId, options);

        var pagedTasks = new
        {
            tasks = tasks.Select(t => t.ToEntity()),
            maxPages
        };

        return Ok(pagedTasks);
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateToDoTaskDto taskDto)
    {
        User.TryGetUserId(out int userId);

        if (userId == default)
            return BadRequest();

        var newTask = await service.CreateTaskAsync(taskDto.ToModel(userId));
        return CreatedAtAction(nameof(Get), new { id = newTask.Id }, newTask);
    }

    [Authorize]
    [HttpPut]
    public async Task<IActionResult> Update([FromBody] ToDoTaskDto taskDto)
    {
        User.TryGetUserId(out int userId);

        if (userId == default)
            return BadRequest();

        var task = taskDto.ToEntity(userId);

        await service.UpdateTaskAsync(task);
        return NoContent();
    }

    [Authorize]
    [HttpDelete("{taskId}")]
    public async Task<IActionResult> Remove(int taskId)
    {
        await service.RemoveTaskAsync(taskId);
        return NoContent();
    }
}
