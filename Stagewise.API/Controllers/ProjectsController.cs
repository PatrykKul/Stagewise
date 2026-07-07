using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Stagewise.API.DTOs;
using Stagewise.Domain.Entities;
using Stagewise.Infrastructure.Data;

namespace Stagewise.API.Controllers;

[ApiController]
[Route("api/[controller]")]  // => /api/projects
[Authorize]                  // caly kontroler wymaga tokena JWT
public class ProjectsController : ControllerBase
{
    private readonly AppDbContext _db;

    public ProjectsController(AppDbContext db) => _db = db;

    // Wyciagamy ID zalogowanego uzytkownika z tokena JWT
    // ClaimTypes.NameIdentifier to to co ustawilismy w JwtService jako user.Id
    private int UserId => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

    // Helper — zamienia encje Project na DTO ProjectResponse
    private static ProjectResponse ToResponse(Project p) => new(
        p.Id, p.Name, p.ClientName, p.ClientEmail, p.SiteUrl,
        p.CurrentStage.ToString(),  // enum -> string np. "Design"
        p.ShareToken,
        p.CreatedAt, p.UpdatedAt,
        p.Requirements.Count,
        p.Requirements.Count(r => r.IsCompleted)
    );

    // GET /api/projects — lista wszystkich projektow zalogowanego uzytkownika
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var projects = await _db.Projects
            .Include(p => p.Requirements)           // JOIN z tabel Requirements
            .Where(p => p.UserId == UserId)         // tylko moje projekty
            .OrderByDescending(p => p.UpdatedAt)    // najnowsze pierwsze
            .ToListAsync();

        return Ok(projects.Select(ToResponse));
    }

    // GET /api/projects/5 — jeden projekt z notatkami
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var project = await _db.Projects
            .Include(p => p.Requirements)
            .Include(p => p.StageNotes)
            .FirstOrDefaultAsync(p => p.Id == id && p.UserId == UserId);

        // Jesli nie istnieje LUB nalezy do kogos innego — 404
        return project == null ? NotFound() : Ok(ToResponse(project));
    }

    // POST /api/projects — nowy projekt
    [HttpPost]
    public async Task<IActionResult> Create(CreateProjectRequest req)
    {
        var project = new Project
        {
            Name = req.Name,
            ClientName = req.ClientName,
            ClientEmail = req.ClientEmail,
            SiteUrl = req.SiteUrl,
            UserId = UserId  // przypisujemy do zalogowanego uzytkownika
            // ShareToken i CurrentStage maja wartosci domyslne w encji
        };

        _db.Projects.Add(project);
        await _db.SaveChangesAsync();

        // 201 Created z headerem Location: /api/projects/5
        return CreatedAtAction(nameof(GetById), new { id = project.Id }, ToResponse(project));
    }

    // PUT /api/projects/5 — edycja projektu (nazwa, klient, link)
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateProjectRequest req)
    {
        var project = await _db.Projects
            .Include(p => p.Requirements)
            .FirstOrDefaultAsync(p => p.Id == id && p.UserId == UserId);
        if (project == null) return NotFound();

        project.Name = req.Name;
        project.ClientName = req.ClientName;
        project.ClientEmail = req.ClientEmail;
        project.SiteUrl = req.SiteUrl;
        project.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return Ok(ToResponse(project));
    }

    // PATCH /api/projects/5/stage — zmiana etapu (Briefing -> Design -> Implementation...)
    // PATCH zamiast PUT bo zmieniamy tylko jedno pole, nie caly obiekt
    [HttpPatch("{id}/stage")]
    public async Task<IActionResult> UpdateStage(int id, UpdateStageRequest req)
    {
        var project = await _db.Projects
            .Include(p => p.Requirements)
            .FirstOrDefaultAsync(p => p.Id == id && p.UserId == UserId);
        if (project == null) return NotFound();

        project.CurrentStage = req.Stage;
        project.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return Ok(ToResponse(project));
    }

    // DELETE /api/projects/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var project = await _db.Projects
            .FirstOrDefaultAsync(p => p.Id == id && p.UserId == UserId);
        if (project == null) return NotFound();

        _db.Projects.Remove(project);
        await _db.SaveChangesAsync();
        return NoContent();  // 204 — sukces, brak tresci do zwrocenia
    }
}
