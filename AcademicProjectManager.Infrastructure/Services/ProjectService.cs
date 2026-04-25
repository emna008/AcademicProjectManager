using AcademicProjectManager.Application.Contracts.Dtos;
using AcademicProjectManager.Application.Contracts.Services;
using AcademicProjectManager.Domain.Entities;
using AcademicProjectManager.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AcademicProjectManager.Infrastructure.Services;

public sealed class ProjectService(AppDbContext dbContext) : IProjectService
{
    public async Task<IReadOnlyList<ProjectDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.Projects
            .AsNoTracking()
            .OrderBy(p => p.Name)
            .Select(p => new ProjectDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                StartDate = p.StartDate,
                EndDate = p.EndDate
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<ProjectDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await dbContext.Projects
            .AsNoTracking()
            .Where(p => p.Id == id)
            .Select(p => new ProjectDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                StartDate = p.StartDate,
                EndDate = p.EndDate
            })
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<int> CreateAsync(ProjectDto dto, CancellationToken cancellationToken = default)
    {
        var project = new Project
        {
            Name = dto.Name.Trim(),
            Description = dto.Description?.Trim(),
            StartDate = dto.StartDate,
            EndDate = dto.EndDate
        };

        dbContext.Projects.Add(project);
        await dbContext.SaveChangesAsync(cancellationToken);
        return project.Id;
    }

    public async Task UpdateAsync(ProjectDto dto, CancellationToken cancellationToken = default)
    {
        var project = await dbContext.Projects.FirstOrDefaultAsync(p => p.Id == dto.Id, cancellationToken)
            ?? throw new InvalidOperationException($"Project {dto.Id} not found.");

        project.Name = dto.Name.Trim();
        project.Description = dto.Description?.Trim();
        project.StartDate = dto.StartDate;
        project.EndDate = dto.EndDate;

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var project = await dbContext.Projects.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        if (project is null)
        {
            return;
        }

        dbContext.Projects.Remove(project);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}

