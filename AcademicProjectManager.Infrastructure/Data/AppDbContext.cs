using AcademicProjectManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AcademicProjectManager.Infrastructure.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<ProjectTask> Tasks => Set<ProjectTask>();
    public DbSet<Member> Members => Set<Member>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Member>()
            .HasIndex(x => x.Email)
            .IsUnique();

        modelBuilder.Entity<ProjectTask>()
            .HasIndex(x => new { x.ProjectId, x.Status });

        modelBuilder.Entity<ProjectTask>()
            .HasIndex(x => x.DueDate);

        modelBuilder.Entity<ProjectTask>()
            .HasOne(x => x.Member)
            .WithMany(x => x.AssignedTasks)
            .HasForeignKey(x => x.MemberId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}

