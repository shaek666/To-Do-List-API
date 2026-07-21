using ToDoList.Services;
using ToDoList.Dtos.Tasks;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace ToDoList.Controllers;
[ApiController]
[Route("api/tasks")]
[Authorize]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;
    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }
    private Guid GetUserId() => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<IActionResult> GetAllTasks([FromQuery] TaskListQuery query, CancellationToken ct)
    {
        var userId = GetUserId();
        var result = await _taskService.GetAllAsync(userId, query, ct);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetTaskById(Guid id, CancellationToken ct)
    {
        var userId = GetUserId();
        var result = await _taskService.GetByIdAsync(userId, id, ct);
        if (result is null) return NotFound();
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> CreateTask([FromBody] CreateTaskRequest request, CancellationToken ct)
    {
        var userId = GetUserId();
        var result = await _taskService.CreateAsync(userId, request, ct);
        return CreatedAtAction(null, null, result);
    }

    [HttpPatch("{id:guid}")]
    public async Task<IActionResult> UpdateTask(Guid id, [FromBody] UpdateTaskRequest request, CancellationToken ct)
    {
        var userId = GetUserId();
        var result = await _taskService.UpdateAsync(userId, id, request, ct);
        if (result is null) return NotFound();
        return Ok(result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteTask(Guid id, CancellationToken ct)
    {
        var userId = GetUserId();
        var result = await _taskService.DeleteAsync(userId, id, ct);
        if (result is false) return NotFound();
        return NoContent();
    }
}