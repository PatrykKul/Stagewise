using Stagewise.Domain.Enums;

namespace Stagewise.Domain.Entities;

public class StageNote
{
    public int Id { get; set; }
    public string Content { get; set; } = string.Empty;
    public ProjectStage Stage { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int ProjectId { get; set; }
    public Project Project { get; set; } = null!;
}