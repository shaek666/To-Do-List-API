using ToDoList.Dtos.Auth;
using ToDoList.Models;

namespace ToDoList.Services;
public interface IAuthService
{
    Task<User> RegisterAsync(RegisterRequest request);
    Task<LoginResponse> LoginAsync(LoginRequest request);
    (string Token, DateTime ExpiresAt) GenerateToken(User user);
}