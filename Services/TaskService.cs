using ToDoList.Data;
using ToDoList.Models;
using ToDoList.Dtos.Tasks;
using ToDoList.Dtos.Common;
using Microsoft.EntityFrameworkCore;

namespace ToDoList.Services;

public class TaskService : ITaskService
{
    private readonly AppDbContext _db;
    public TaskService(AppDbContext appDbContext)
    {
        _db = appDbContext;
    }
    private TaskResponse MapToResponse(TodoTask task)
    {
        return new TaskResponse
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            Status = task.Status,
            CreatedAt = task.CreatedAt,
            UpdatedAt = task.UpdatedAt
        };
    }

    public async Task<PagedResult<TaskResponse>> GetAllAsync(Guid userId, TaskListQuery query, CancellationToken ct = default)
    {
        var tasksQuery = _db.TodoTasks.Where(t => t.UserId == userId);

        if (query.Status is not null)
        {
            var parsedStatus = Enum.Parse<TodoTaskStatus>(query.Status);
            tasksQuery = tasksQuery.Where(t => t.Status == parsedStatus);
        }

        if(query.Search is not null)
        {
            tasksQuery = tasksQuery.Where(t => EF.Functions.ILike(t.Title, $"%{query.Search}%"));
        }

        var total = await tasksQuery.CountAsync(ct);
        var items = await tasksQuery.OrderBy(t => t.CreatedAt).Skip(
            (query.Page - 1) * query.PerPage
        ).Take(query.PerPage).ToListAsync(ct);
        var mapped = items.Select(t => MapToResponse(t)).ToList();

        return new PagedResult<TaskResponse>
        {
            Items = mapped,
            Page = query.Page,
            PerPage = query.PerPage,
            Total = total,
            TotalPages = (int)Math.Ceiling(total / (double)query.PerPage),
            Links = new PagedLinks
            {
                Self = $"/api/tasks?Page={query.Page}&PerPage={query.PerPage}"
            }
        };
    }

    public async Task<TaskResponse?> GetByIdAsync(Guid userId, Guid taskId, CancellationToken ct = default)
    {
        var task = await _db.TodoTasks.Where(t => t.UserId == userId && t.Id == taskId).FirstOrDefaultAsync(ct);
        if (task is null) return null;
        return MapToResponse(task);
    }

    public async Task<TaskResponse> CreateAsync(Guid userId, CreateTaskRequest request, CancellationToken ct = default)
    {
        var task = new TodoTask
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Title = request.Title,
            Description = request.Description,
            Status = TodoTaskStatus.Pending,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        _db.TodoTasks.Add(task);
        await _db.SaveChangesAsync(ct);
        return MapToResponse(task);
    }

    public async Task<TaskResponse?> UpdateAsync(Guid userId, Guid taskId, UpdateTaskRequest request, CancellationToken ct = default)
    {
        var updatedTask = await _db.TodoTasks.FirstOrDefaultAsync(t => t.UserId == userId && t.Id == taskId, ct);
        if (updatedTask is null) return null;
        if (request.Title is not null) updatedTask.Title = request.Title;
        if (request.Description is not null) updatedTask.Description = request.Description;
        if (request.Status is not null) updatedTask.Status = Enum.Parse<TodoTaskStatus>(request.Status);
        updatedTask.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);
        return MapToResponse(updatedTask);
    }

    public async Task<bool> DeleteAsync(Guid userId, Guid taskId, CancellationToken ct = default)
    {
        var task = await _db.TodoTasks.Where(t => t.UserId == userId && t.Id == taskId).FirstOrDefaultAsync(ct);
        if (task is null ) return false;
        _db.TodoTasks.Remove(task);
        await _db.SaveChangesAsync(ct);
        return true;
    }
}