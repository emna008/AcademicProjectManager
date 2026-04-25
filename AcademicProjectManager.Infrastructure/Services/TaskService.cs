using AcademicProjectManager.Application.Contracts.Dtos;
using AcademicProjectManager.Application.Contracts.Services;
using AcademicProjectManager.Domain.Entities;
using AcademicProjectManager.Domain.Enums;
using AcademicProjectManager.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AcademicProjectManager.Infrastructure.Services;

public sealed class TaskService(AppDbContext dbContext) : ITaskService
{
    public async Task<IReadOnlyList<TaskDto>> GetFilteredAsync(TaskFilterDto filter, CancellationToken cancellationToken = default)
    {
        var query = dbContext.Tasks
            .AsNoTracking()
            .Include(t => t.Project)
            .Include(t => t.Member)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.SearchTitle))
        {
            var search = filter.SearchTitle.Trim().ToLowerInvariant();
            query = query.Where(t => t.Title.ToLower().Contains(search));
        }

        if (filter.Status.HasValue)
        {
            query = query.Where(t => t.Status == filter.Status.Value);
        }

        if (filter.ProjectId.HasValue)
        {
            query = query.Where(t => t.ProjectId == filter.ProjectId.Value);
        }

        if (filter.MemberId.HasValue)
        {
            query = query.Where(t => t.MemberId == filter.MemberId.Value);
        }

        var today = DateOnly.FromDateTime(DateTime.Today);

        return await query
            .OrderBy(t => t.DueDate)
            .ThenBy(t => t.Title)
            .Select(t => new TaskDto
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                Status = t.Status,
                DueDate = t.DueDate,
                ProjectId = t.ProjectId,
                MemberId = t.MemberId,
                ProjectName = t.Project!.Name,
                MemberName = t.Member != null ? t.Member.Name : null,
                IsLate = t.DueDate < today && t.Status != WorkStatus.Done
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<TaskDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);

        return await dbContext.Tasks
            .AsNoTracking()
            .Include(t => t.Project)
            .Include(t => t.Member)
            .Where(t => t.Id == id)
            .Select(t => new TaskDto
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                Status = t.Status,
                DueDate = t.DueDate,
                ProjectId = t.ProjectId,
                MemberId = t.MemberId,
                ProjectName = t.Project!.Name,
                MemberName = t.Member != null ? t.Member.Name : null,
                IsLate = t.DueDate < today && t.Status != WorkStatus.Done
            })
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<int> CreateAsync(TaskDto dto, CancellationToken cancellationToken = default)
    {
        var task = new ProjectTask
        {
            Title = dto.Title.Trim(),
            Description = dto.Description?.Trim(),
            Status = dto.Status,
            DueDate = dto.DueDate,
            ProjectId = dto.ProjectId,
            MemberId = dto.MemberId
        };

        dbContext.Tasks.Add(task);
        await dbContext.SaveChangesAsync(cancellationToken);
        return task.Id;
    }

    public async Task UpdateAsync(TaskDto dto, CancellationToken cancellationToken = default)
    {
        var task = await dbContext.Tasks.FirstOrDefaultAsync(t => t.Id == dto.Id, cancellationToken)
            ?? throw new InvalidOperationException($"Task {dto.Id} not found.");

        task.Title = dto.Title.Trim();
        task.Description = dto.Description?.Trim();
        task.Status = dto.Status;
        task.DueDate = dto.DueDate;
        task.ProjectId = dto.ProjectId;
        task.MemberId = dto.MemberId;

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var task = await dbContext.Tasks.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
        if (task is null)
        {
            return;
        }

        dbContext.Tasks.Remove(task);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public Task<int> GetLateTasksCountAsync(CancellationToken cancellationToken = default)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        return dbContext.Tasks.CountAsync(t => t.DueDate < today && t.Status != WorkStatus.Done, cancellationToken);
    }
}

