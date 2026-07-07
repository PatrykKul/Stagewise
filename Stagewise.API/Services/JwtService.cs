using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Stagewise.Domain.Entities;

namespace Stagewise.API.Services;

public class JwtService
{
    private readonly IConfiguration _config;

    // IConfiguration to dostep do appsettings.json — jak os.environ w Pythonie
    public JwtService(IConfiguration config)
    {
        _config = config;
    }

    public string GenerateToken(User user)
    {
        // Klucz do podpisania tokena — bierzemy z appsettings.json
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        // Claims = dane zakodowane w tokenie (kto to jest)
        // Dzieki temu w kontrolerze mozemy wyciagnac User.Id bez zapytania do bazy
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Name, user.Name)
        };

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(double.Parse(_config["Jwt:ExpiryHours"]!)),
            signingCredentials: credentials
        );

        // Serializujemy token do stringa: "eyJhbGciOiJIUzI1NiJ9.eyJzdWIiOiIxIn0.xxx"
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
