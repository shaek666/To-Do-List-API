using System.ComponentModel.DataAnnotations;

namespace ToDoList.Dtos.Tasks;

public sealed record CreateTaskRequest
{
    [Required, StringLength(200)]
    public string Title { get; init; } = default!;
    [StringLength(2000)]
    public string? Description { get; init; }
}