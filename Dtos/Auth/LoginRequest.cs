using System.ComponentModel.DataAnnotations;

namespace ToDoList.Dtos.Auth;

public sealed record LoginRequest
{
    [Required, StringLength(50, MinimumLength = 3), RegularExpression(@"^[a-zA-Z0-9_]+$", ErrorMessage = "Username must be alphanumeric.")]
    public string Username { get; init; } = default!;

    [Required, StringLength(100, MinimumLength = 8)]
    public string Password { get; init; } = default!;
}