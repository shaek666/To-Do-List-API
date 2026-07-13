using System.ComponentModel.DataAnnotations;

namespace ToDoList.Dtos.Tasks;

public sealed record TaskListQuery
{
    public string? Status { get; init; }
    public string? Search { get; init; }
    [Range(1, int.MaxValue)]
    public int Page { get; init; } = 1;
    [Range(1, 100)]
    public int PerPage { get; init; } = 20;
}