using AcademicProjectManager.Domain.Entities;
using AcademicProjectManager.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace AcademicProjectManager.Infrastructure.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext dbContext, CancellationToken cancellationToken = default)
    {
        if (await dbContext.Projects.AnyAsync(cancellationToken))
        {
            return;
        }

        var members = new List<Member>
        {
            new() { Name = "Alice Martin", Email = "alice@academic.local" },
            new() { Name = "Karim Ben", Email = "karim@academic.local" },
            new() { Name = "Sonia Trabelsi", Email = "sonia@academic.local" }
        };

        var projects = new List<Project>
        {
            new() { Name = "AI Research Portal", Description = "Data and model management portal", StartDate = DateOnly.FromDateTime(DateTime.Today.AddDays(-45)), EndDate = DateOnly.FromDateTime(DateTime.Today.AddDays(60)) },
            new() { Name = "Student Mobile App", Description = "University student companion app", StartDate = DateOnly.FromDateTime(DateTime.Today.AddDays(-30)), EndDate = DateOnly.FromDateTime(DateTime.Today.AddDays(90)) }
        };

        await dbContext.Members.AddRangeAsync(members, cancellationToken);
        await dbContext.Projects.AddRangeAsync(projects, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);

        var tasks = new List<ProjectTask>
        {
            new() { Title = "Define Architecture", Description = "Prepare architecture diagrams", Status = WorkStatus.Done, DueDate = DateOnly.FromDateTime(DateTime.Today.AddDays(-20)), ProjectId = projects[0].Id, MemberId = members[0].Id },
            new() { Title = "Set up Database", Description = "Create schema and migrations", Status = WorkStatus.InProgress, DueDate = DateOnly.FromDateTime(DateTime.Today.AddDays(-2)), ProjectId = projects[0].Id, MemberId = members[1].Id },
            new() { Title = "Build Auth Module", Description = "Identity and roles", Status = WorkStatus.Todo, DueDate = DateOnly.FromDateTime(DateTime.Today.AddDays(10)), ProjectId = projects[0].Id, MemberId = members[2].Id },
            new() { Title = "UI Wireframes", Description = "Main app pages wireframes", Status = WorkStatus.Done, DueDate = DateOnly.FromDateTime(DateTime.Today.AddDays(-5)), ProjectId = projects[1].Id, MemberId = members[2].Id },
            new() { Title = "Task API Integration", Description = "Connect mobile app to APIs", Status = WorkStatus.InProgress, DueDate = DateOnly.FromDateTime(DateTime.Today.AddDays(6)), ProjectId = projects[1].Id, MemberId = members[0].Id }
        };

        await dbContext.Tasks.AddRangeAsync(tasks, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}

