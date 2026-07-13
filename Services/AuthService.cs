using System.IdentityModel.Tokens.Jwt;
using System.Security.Authentication;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ToDoList.Data;
using ToDoList.Dtos.Auth;
using ToDoList.Exceptions;
using ToDoList.Models;

namespace ToDoList.Services;
public class AuthService : IAuthService
{
    private readonly IConfiguration _configuration;
    private readonly AppDbContext _db; 
    public AuthService(AppDbContext db, IConfiguration configuration)
    {
        _configuration = configuration;
        _db = db;
    }
    public (string Token, DateTime ExpiresAt) GenerateToken(User user)
    {
        var expiresAt = DateTime.UtcNow.AddHours(
        _configuration.GetValue<double>("Jwt:ExpiryHours"));

        var key = new SymmetricSecurityKey(
        Encoding.UTF8.GetBytes(_configuration["Jwt:Secret"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username)
        };

        var token = new JwtSecurityToken(
            issuer: "TodoApi",
            audience: "TodoApi",
            claims: claims,
            expires: expiresAt,
            signingCredentials: credentials);

        return (new JwtSecurityTokenHandler().WriteToken(token), expiresAt);
}

    public async Task<User> RegisterAsync(RegisterRequest request)
    {
            var user = new User
            {
                Id = Guid.NewGuid(),
                Username = request.Username,
                Email = request.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                CreatedAt = DateTime.UtcNow
            };
            _db.Users.Add(user);
            await _db.SaveChangesAsync();
            return user;
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest request)
    {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Username == request.Username);
            if (user is null) throw new InvalidCredentialException();

            bool valid = BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);
            if (!valid) throw new InvalidCredentialException();

            var (token, expiresAt) = GenerateToken(user);
            return new LoginResponse { Token = token, Username = user.Username, ExpiresAt = expiresAt };
    }
}