using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Stagewise.API.DTOs;
using Stagewise.Domain.Entities;
using Stagewise.Infrastructure.Data;

namespace Stagewise.API.Controllers;

[ApiController]
[Route("api/projects/{projectId}/requirements")]  // zagniezdzona trasa
[Authorize]
public class RequirementsController : ControllerBase
{
    private readonly AppDbContext _db;

    public RequirementsController(AppDbContext db) => _db = db;

    private int UserId => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

    // Pomocnik — sprawdza czy projekt istnieje i nalezy do mnie
    private async Task<Project?> GetProject(int projectId) =>
        await _db.Projects.FirstOrDefaultAsync(p => p.Id == projectId && p.UserId == UserId);

    private static RequirementResponse ToResponse(Requirement r) =>
        new(r.Id, r.Description, r.IsCompleted, r.CreatedAt);

    // GET /api/projects/5/requirements
    [HttpGet]
    public async Task<IActionResult> GetAll(int projectId)
    {
        if (await GetProject(projectId) == null) return NotFound();

        var requirements = await _db.Requirements
            .Where(r => r.ProjectId == projectId)
            .OrderBy(r => r.CreatedAt)
            .ToListAsync();

        return Ok(requirements.Select(ToResponse));
    }

    // POST /api/projects/5/requirements — dodaj wymaganie
    [HttpPost]
    public async Task<IActionResult> Create(int projectId, CreateRequirementRequest req)
    {
        if (await GetProject(projectId) == null) return NotFound();

        var requirement = new Requirement
        {
            Description = req.Description,
            ProjectId = projectId
        };

        _db.Requirements.Add(requirement);
        await _db.SaveChangesAsync();
        return Ok(ToResponse(requirement));
    }

    // PATCH /api/projects/5/requirements/3/complete — toggle (odhacz/odznacz)
    [HttpPatch("{id}/complete")]
    public async Task<IActionResult> ToggleComplete(int projectId, int id)
    {
        if (await GetProject(projectId) == null) return NotFound();

        var requirement = await _db.Requirements
            .FirstOrDefaultAsync(r => r.Id == id && r.ProjectId == projectId);
        if (requirement == null) return NotFound();

        // Toggle: true -> false, false -> true
        requirement.IsCompleted = !requirement.IsCompleted;
        await _db.SaveChangesAsync();
        return Ok(ToResponse(requirement));
    }

    // DELETE /api/projects/5/requirements/3
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int projectId, int id)
    {
        if (await GetProject(projectId) == null) return NotFound();

        var requirement = await _db.Requirements
            .FirstOrDefaultAsync(r => r.Id == id && r.ProjectId == projectId);
        if (requirement == null) return NotFound();

        _db.Requirements.Remove(requirement);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
