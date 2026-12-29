using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ConsoleApp1.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

public class User
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
public record LoginDto(string? Username, string? Password);
public static class Auth
{
    public static void auth(this WebApplication app)
    {
        var hasher = new PasswordHasher<User>();
        app.MapPost("/api/auth/register", async (LoginDto dto, AppDbContext db) =>
        {
            var name = dto.Username?.Trim().ToLowerInvariant();
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(dto.Password))
            {
                return Results.BadRequest("Username and password are required.");
            }
            if (name.Length < 3 || dto.Password.Length < 8)
            {
                return Results.BadRequest("Username must be at least 3 characters long and password must be at least 8 characters long.");
            }
            if (await db.Set<User>().AnyAsync(u => u.Name == name))
            {
                return Results.Conflict("Username already exists.");
            }
            var user = new User
            {
                Name = name,
                
            };
            user.Password = hasher.HashPassword(user, dto.Password!);
            db.Add(user);
            await db.SaveChangesAsync();
            return Results.Ok(new { message = "User registered successfully." });
        });
        app.MapPost("/api/auth/login", async (LoginDto dto, AppDbContext db) =>
        {
            var name = dto.Username?.Trim().ToLowerInvariant();
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(dto.Password))
            {
                return Results.BadRequest("Username and password are required.");
            }
            var user = await db.Set<User>().FirstOrDefaultAsync(u => u.Name == name);
            if (user == null)
            {
                return Results.Unauthorized();
            }
            
            var result = hasher.VerifyHashedPassword(user, user.Password, dto.Password);
            if (result == PasswordVerificationResult.Failed)
            {
                return Results.Unauthorized();
            }
            return Results.Ok(new { message = "Login successful." });
        });
        
    }
}