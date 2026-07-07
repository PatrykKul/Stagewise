using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Stagewise.API.Services;
using Stagewise.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);

// ── BAZA DANYCH ────────────────────────────────────────────────────────
// Rejestrujemy AppDbContext z SQLite
// "Data Source=stagewise.db" — plik na dysku obok pliku exe
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Default")));

// ── SERWISY ────────────────────────────────────────────────────────────
// AddScoped = nowa instancja na kazde zadanie HTTP (jak scope w FastAPI)
builder.Services.AddScoped<JwtService>();

// ── JWT AUTHENTICATION ─────────────────────────────────────────────────
// Konfigurujemy jak ASP.NET Core ma weryfikowac tokeny JWT
var jwtKey = builder.Configuration["Jwt:Key"]!;
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,        // sprawdza czy token nie wygas
            ValidateIssuerSigningKey = true, // sprawdza podpis
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddAuthorization();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// ── SWAGGER ────────────────────────────────────────────────────────────
// Swagger UI z obsluga JWT — mozesz kliknac "Authorize" i wkleic token
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Stagewise API",
        Version = "v1",
        Description = "Client project tracking portal for web agencies"
    });

    // Dodajemy przycisk "Authorize" do Swagger UI
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "Enter: Bearer {your token}",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

// ── CORS ───────────────────────────────────────────────────────────────
// Pozwala przegladarce z innej domeny (np. frontend Next.js) wywolywac to API
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

var app = builder.Build();

// ── AUTO-MIGRACJA ──────────────────────────────────────────────────────
// Przy starcie aplikacji tworzy baze danych jesli nie istnieje
// Jak create_all() w SQLAlchemy
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

// ── MIDDLEWARE PIPELINE ────────────────────────────────────────────────
// Kolejnosc ma znaczenie — Authentication musi byc przed Authorization
app.UseSwagger();
app.UseSwaggerUI();
app.UseCors("AllowAll");
app.UseAuthentication();  // "kim jestes?" — weryfikuje token
app.UseAuthorization();   // "czy mozesz to zrobic?" — sprawdza [Authorize]
app.MapControllers();
app.Run();
