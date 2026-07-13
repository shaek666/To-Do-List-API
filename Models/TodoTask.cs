namespace ToDoList.Models;

public sealed class TodoTask
{
    public Guid Id { get; init; }
    public Guid UserId { get; init; }
    public string Title { get; init; } = string.Empty;
    public string? Description { get; init; }
    public TodoTaskStatus Status { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime UpdatedAt { get; init; }
    public User User { get; init; } = null!;
}

public enum TodoTaskStatus
{
    Pending = 0,
    InProgress = 1,
    Completed = 2
}