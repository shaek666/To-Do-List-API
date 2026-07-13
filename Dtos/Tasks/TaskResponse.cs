using ToDoList.Models;

namespace ToDoList.Dtos.Tasks;

public sealed record TaskResponse
{
    public Guid Id { get; init; }
    public string Title { get; init; } = default!;
    public string? Description { get; init; }
    public TodoTaskStatus Status { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime UpdatedAt { get; init; }
}