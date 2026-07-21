namespace ToDoList.Models;

public sealed class TodoTask
{
    public Guid Id { get; init; }
    public Guid UserId { get; init; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public TodoTaskStatus Status { get; set; }
    public DateTime CreatedAt { get; init; }
    public DateTime UpdatedAt { get; set; }
    public User User { get; init; } = null!;
}

public enum TodoTaskStatus
{
    Pending = 0,
    InProgress = 1,
    Completed = 2
}