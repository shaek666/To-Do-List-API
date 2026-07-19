using ToDoList.Data;
using ToDoList.Dtos.Common;
using ToDoList.Dtos.Tasks;
using ToDoList.Models;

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

    public async Task<PagedResult<TaskResponse>> GetAllAsync(Guid userId, TaskListQuery query)
    {
        var tasksQuery = _db.TodoTasks.Where(t => t.UserId == userId);

        if (query.Status is not null)
        {
            var parsedStatus = Enum.Parse<TodoTaskStatus>(query.Status);
            tasksQuery = tasksQuery.Where(t => t.Status == parsedStatus);
        }

        if(query.Search is not null)
        {
            
        }
    }
}