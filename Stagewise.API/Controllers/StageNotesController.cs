using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Stagewise.API.DTOs;
using Stagewise.Domain.Entities;
using Stagewise.Infrastructure.Data;

namespace Stagewise.API.Controllers;

[ApiController]
[Route("api/projects/{projectId}/notes")]
[Authorize]
public class StageNotesController : ControllerBase
{
    private readonly AppDbContext _db;

    public StageNotesController(AppDbContext db) => _db = db;

    private int UserId => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

    private async Task<Project?> GetProject(int projectId) =>
        await _db.Projects.FirstOrDefaultAsync(p => p.Id == projectId && p.UserId == UserId);

    private static StageNoteResponse ToResponse(StageNote n) =>
        new(n.Id, n.Content, n.Stage.ToString(), n.CreatedAt);

    // GET /api/projects/5/notes
    [HttpGet]
    public async Task<IActionResult> GetAll(int projectId)
    {
        if (await GetProject(projectId) == null) return NotFound();

        var notes = await _db.StageNotes
            .Where(n => n.ProjectId == projectId)
            .OrderBy(n => n.CreatedAt)
            .ToListAsync();

        return Ok(notes.Select(ToResponse));
    }

    // POST /api/projects/5/notes — dodaj notatke do etapu
    // Body: { "content": "Wyslalem makiete do akceptacji", "stage": 1 }
    // stage: 0=Briefing, 1=Design, 2=Implementation, 3=Testing, 4=Deployment, 5=Maintenance
    [HttpPost]
    public async Task<IActionResult> Create(int projectId, CreateStageNoteRequest req)
    {
        if (await GetProject(projectId) == null) return NotFound();

        var note = new StageNote
        {
            Content = req.Content,
            Stage = req.Stage,
            ProjectId = projectId
        };

        _db.StageNotes.Add(note);
        await _db.SaveChangesAsync();
        return Ok(ToResponse(note));
    }

    // DELETE /api/projects/5/notes/2
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int projectId, int id)
    {
        if (await GetProject(projectId) == null) return NotFound();

        var note = await _db.StageNotes
            .FirstOrDefaultAsync(n => n.Id == id && n.ProjectId == projectId);
        if (note == null) return NotFound();

        _db.StageNotes.Remove(note);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
