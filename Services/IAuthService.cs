using ToDoList.Models;
using ToDoList.Dtos.Auth;

namespace ToDoList.Services;
public interface IAuthService
{
    Task<User> RegisterAsync(RegisterRequest request, CancellationToken ct = default);
    Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken ct = default);
    (string Token, DateTime ExpiresAt) GenerateToken(User user);
}