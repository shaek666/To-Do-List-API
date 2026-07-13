namespace ToDoList.Dtos.Common;

public sealed record PagedResult<T>
{
    public required List<T> Items { get; init; }
    public required int Page { get; init; }
    public required int PerPage { get; init; }
    public required int Total { get; init; }
    public required int TotalPages { get; init; }
    public required PagedLinks? Links { get; init; }
}

public sealed record PagedLinks
{
    public required string Self { get; init; }
    public string? Next { get; init; }
    public string? Last { get; init; }
}