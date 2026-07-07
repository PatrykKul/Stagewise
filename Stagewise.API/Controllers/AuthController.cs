using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Stagewise.API.DTOs;
using Stagewise.API.Services;
using Stagewise.Domain.Entities;
using Stagewise.Infrastructure.Data;

namespace Stagewise.API.Controllers;

[ApiController]
[Route("api/[controller]")]  // => /api/auth
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly JwtService _jwt;

    // Dependency Injection — ASP.NET Core sam tworzy i wstrzykuje te obiekty
    // Jak @Depends() w FastAPI
    public AuthController(AppDbContext db, JwtService jwt)
    {
        _db = db;
        _jwt = jwt;
    }

    // POST /api/auth/register
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest req)
    {
        // Sprawdzamy czy email juz istnieje
        if (await _db.Users.AnyAsync(u => u.Email == req.Email))
            return Conflict("Email is already in use.");

        var user = new User
        {
            Name = req.Name,
            Email = req.Email,
            // Nigdy nie zapisujemy hasla jawnie — tylko hash
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password)
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();  // INSERT do bazy

        var token = _jwt.GenerateToken(user);
        return Ok(new AuthResponse(token, user.Name, user.Email));
    }

    // POST /api/auth/login
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest req)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == req.Email);

        // Verify porownuje haslo z hashem — bez odkodowywania, bezpiecznie
        if (user == null || !BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash))
            return Unauthorized("Invalid email or password.");

        var token = _jwt.GenerateToken(user);
        return Ok(new AuthResponse(token, user.Name, user.Email));
    }
}
