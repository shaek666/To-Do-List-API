using ToDoList.Dtos.Tasks;
using ToDoList.Dtos.Common;

namespace ToDoList.Services;

public interface ITaskService
{
    Task<PagedResult<TaskResponse>> GetAllAsync(Guid userId, TaskListQuery query);
    Task<TaskResponse?> GetByIdAsync(Guid userId, Guid taskId);
    Task<TaskResponse> CreateAsync(Guid userId, CreateTaskRequest request);
    Task<TaskResponse?> UpdateAsync(Guid userId, Guid taskId, UpdateTaskRequest request);
    Task<bool> DeleteAsync(Guid userId, Guid taskId);
}