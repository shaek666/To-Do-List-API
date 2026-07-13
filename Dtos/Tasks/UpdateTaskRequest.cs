using System.ComponentModel.DataAnnotations;
using ToDoList.Models;

namespace ToDoList.Dtos.Tasks;

public sealed record UpdateTaskRequest
{
    [StringLength(200)]
    public string? Title { get; init; }
    [StringLength(2000)]
    public string? Description { get; init; }
    [EnumDataType(typeof(TodoTaskStatus))]
    public string? Status { get; init; }
}