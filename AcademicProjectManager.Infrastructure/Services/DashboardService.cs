using AcademicProjectManager.Application.Contracts.Dtos;
using AcademicProjectManager.Application.Contracts.Services;
using AcademicProjectManager.Domain.Enums;
using AcademicProjectManager.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AcademicProjectManager.Infrastructure.Services;

public sealed class DashboardService(AppDbContext dbContext) : IDashboardService
{
    public async Task<DashboardDto> GetDashboardAsync(CancellationToken cancellationToken = default)
    {
        var tasks = await dbContext.Tasks
            .AsNoTracking()
            .Include(t => t.Member)
            .ToListAsync(cancellationToken);

        var total = tasks.Count;
        var done = tasks.Count(t => t.Status == WorkStatus.Done);
        var today = DateOnly.FromDateTime(DateTime.Today);
        var late = tasks.Count(t => t.DueDate < today && t.Status != WorkStatus.Done);

        var completedPercent = total == 0 ? 0 : Math.Round((decimal)done * 100 / total, 2);
        var latePercent = total == 0 ? 0 : Math.Round((decimal)late * 100 / total, 2);
        var healthScore = Math.Round(completedPercent - latePercent, 2);

        var byMember = tasks
            .Where(t => t.MemberId.HasValue && t.Member is not null)
            .GroupBy(t => new { t.MemberId, t.Member!.Name })
            .Select(g =>
            {
                var assigned = g.Count();
                var completed = g.Count(x => x.Status == WorkStatus.Done);
                var lateCount = g.Count(x => x.DueDate < today && x.Status != WorkStatus.Done);
                var completionRate = assigned == 0 ? 0 : Math.Round((decimal)completed * 100 / assigned, 2);

                // Bonus feature: Priority score rewards completion and penalizes delay.
                var priorityScore = Math.Round(completionRate - (lateCount * 10m), 2);

                return new MemberPerformanceDto
                {
                    MemberId = g.Key.MemberId!.Value,
                    MemberName = g.Key.Name,
                    AssignedTasks = assigned,
                    CompletedTasks = completed,
                    LateTasks = lateCount,
                    CompletionRate = completionRate,
                    PriorityScore = priorityScore
                };
            })
            .OrderByDescending(m => m.PriorityScore)
            .ToList();

        return new DashboardDto
        {
            ProjectHealth = new ProjectHealthDto
            {
                TotalTasks = total,
                CompletedTasks = done,
                LateTasks = late,
                CompletedPercentage = completedPercent,
                LatePercentage = latePercent,
                HealthScore = healthScore
            },
            StatusChart = new StatusChartDto
            {
                TodoCount = tasks.Count(t => t.Status == WorkStatus.Todo),
                InProgressCount = tasks.Count(t => t.Status == WorkStatus.InProgress),
                DoneCount = done
            },
            MemberPerformance = byMember
        };
    }
}

