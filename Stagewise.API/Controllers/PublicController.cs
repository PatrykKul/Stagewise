using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Stagewise.API.DTOs;
using Stagewise.Infrastructure.Data;

namespace Stagewise.API.Controllers;

[ApiController]
[Route("api/public")]
// Celowo BEZ [Authorize] — ten endpoint jest publiczny
public class PublicController : ControllerBase
{
    private readonly AppDbContext _db;

    public PublicController(AppDbContext db) => _db = db;

    // GET /api/public/a3f8c2d1b5e4...
    // Klient dostaje ten link i widzi swoj projekt bez logowania
    [HttpGet("{shareToken}")]
    public async Task<IActionResult> GetProject(string shareToken)
    {
        var project = await _db.Projects
            .Include(p => p.Requirements)
            .Include(p => p.StageNotes)
            .FirstOrDefaultAsync(p => p.ShareToken == shareToken);

        if (project == null) return NotFound();

        // Zwracamy PublicProjectResponse — bez ShareToken, bez danych agencji
        var response = new PublicProjectResponse(
            project.Name,
            project.ClientName,
            project.SiteUrl,
            project.CurrentStage.ToString(),
            project.Requirements
                .OrderBy(r => r.CreatedAt)
                .Select(r => new RequirementResponse(r.Id, r.Description, r.IsCompleted, r.CreatedAt))
                .ToList(),
            project.StageNotes
                .OrderBy(n => n.CreatedAt)
                .Select(n => new StageNoteResponse(n.Id, n.Content, n.Stage.ToString(), n.CreatedAt))
                .ToList()
        );

        return Ok(response);
    }
}
