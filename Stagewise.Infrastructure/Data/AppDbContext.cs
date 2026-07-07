using Microsoft.EntityFrameworkCore;
using Stagewise.Domain.Entities;

namespace Stagewise.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users { get; set; }
    public DbSet<Project> Projects { get; set; }
    public DbSet<Requirement> Requirements { get; set; }
    public DbSet<StageNote> StageNotes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // User -> Projects (one-to-many)
        modelBuilder.Entity<User>()
            .HasMany(u => u.Projects)
            .WithOne(p => p.User)
            .HasForeignKey(p => p.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // Project -> Requirements (one-to-many)
        modelBuilder.Entity<Project>()
            .HasMany(p => p.Requirements)
            .WithOne(r => r.Project)
            .HasForeignKey(r => r.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);

        // Project -> StageNotes (one-to-many)
        modelBuilder.Entity<Project>()
            .HasMany(p => p.StageNotes)
            .WithOne(s => s.Project)
            .HasForeignKey(s => s.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);

        // ShareToken must be unique
        modelBuilder.Entity<Project>()
            .HasIndex(p => p.ShareToken)
            .IsUnique();

        // Email must be unique
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();
    }
}
