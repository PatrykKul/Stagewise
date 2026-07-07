using Stagewise.Domain.Enums;

namespace Stagewise.Domain.Entities;

public class Project
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ClientName { get; set; } = string.Empty;
    public string ClientEmail { get; set; } = string.Empty;
    public string? SiteUrl { get; set; }
    public ProjectStage CurrentStage { get; set; } = ProjectStage.Briefing;
    public string ShareToken { get; set; } = Guid.NewGuid().ToString("N");
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public ICollection<Requirement> Requirements { get; set; } = new List<Requirement>();
    public ICollection<StageNote> StageNotes { get; set; } = new List<StageNote>();
}