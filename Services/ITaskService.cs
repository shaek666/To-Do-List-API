using ToDoList.Dtos.Tasks;
using ToDoList.Dtos.Common;

namespace ToDoList.Services;

public interface ITaskService
{
    Task<PagedResult<TaskResponse>> GetAllAsync(Guid userId, TaskListQuery query, CancellationToken ct = default);
    Task<TaskResponse?> GetByIdAsync(Guid userId, Guid taskId, CancellationToken ct = default);
    Task<TaskResponse> CreateAsync(Guid userId, CreateTaskRequest request, CancellationToken ct = default);
    Task<TaskResponse?> UpdateAsync(Guid userId, Guid taskId, UpdateTaskRequest request, CancellationToken ct = default);
    Task<bool> DeleteAsync(Guid userId, Guid taskId, CancellationToken ct = default);
}