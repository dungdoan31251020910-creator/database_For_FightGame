using Microsoft.AspNetCore.Mvc;
using ConsoleApp1.Data;
using ConsoleApp1.Models;
using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);
var connectionString = Environment.GetEnvironmentVariable("DATABASE_URL") ?? throw new InvalidOperationException("DATABASE_URL environment variable is not set.");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));
var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

var SECRET_API_KEY = Environment.GetEnvironmentVariable("API_KEY") ?? "Roblox_Secret_Key_2026";

app.MapGet("/", () => Results.Ok(new
{
    service = "FightGame Backend API",
    status = "Online 24/7",
    serverTime = DateTime.UtcNow
}

));


app.MapPost("/api/leaderboard/update-stats", async (
    [FromBody] PlayerUpdateDto data,
    [FromHeader(Name = "X-Api-Key")] string? apiKey,
    AppDbContext db) =>
{
    if (apiKey != SECRET_API_KEY)
        return Results.Unauthorized();

    if (data == null || data.UserId <= 0)
        return Results.BadRequest(new { message = "Dữ liệu người chơi không hợp lệ" });
    var player = await db.PlayerStats.FindAsync(data.UserId);
    if (player == null)
    {
        player = new PlayerStat
        {
            Id = data.UserId,
            PlayerName = data.Username,
            HeroName = data.HeroName
        };
        db.PlayerStats.Add(player);
    }
    else
    {
        player.PlayerName = data.Username;
        player.HeroName = data.HeroName;
        player.LastUpdated = DateTime.UtcNow;
    }

    await db.SaveChangesAsync();
    return Results.Ok(new { status = "Success", HeroName = player.HeroName });
});

app.MapGet("/api/leaderboard/player/{userId}", async (long userId, AppDbContext db) =>
{
    var player = await db.PlayerStats.FindAsync(userId);
    if (player == null)
    {
        return Results.Ok(new { UserId = userId,Username = string.Empty, HeroName = string.Empty });
    }
    return Results.Ok(new { player.Id, player.PlayerName, player.HeroName });
});

app.MapGet("/api/leaderboard/top", async (AppDbContext db) =>
{
    var top = await db.PlayerStats
        .OrderByDescending(p => p.HeroName)
        .Take(10)
        .ToListAsync();

    return Results.Ok(top);
});
app.MapGet("/api/leaderboard/all", async (AppDbContext db) =>
{
    var allPlayers = await db.PlayerStats
        .OrderByDescending(p => p.LastUpdated)
        .ToListAsync();
    return Results.Ok(allPlayers);
});
app.Run();

public class PlayerUpdateDto
{
    public long UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string HeroName { get; set; } = string.Empty;
}

