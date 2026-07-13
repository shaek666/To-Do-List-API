namespace ToDoList.Dtos.Auth;

public sealed record LoginResponse
{
    public string Token { get; init; } = default!;
    public string Username { get; init; } = default!;
    public DateTimeOffset ExpiresAt { get; init; }
}