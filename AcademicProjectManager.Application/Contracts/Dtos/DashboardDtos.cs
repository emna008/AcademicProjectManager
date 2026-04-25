namespace AcademicProjectManager.Application.Contracts.Dtos;

public sealed class ProjectHealthDto
{
    public int TotalTasks { get; set; }
    public int CompletedTasks { get; set; }
    public int LateTasks { get; set; }
    public decimal CompletedPercentage { get; set; }
    public decimal LatePercentage { get; set; }
    public decimal HealthScore { get; set; }
}

public sealed class MemberPerformanceDto
{
    public int MemberId { get; set; }
    public string MemberName { get; set; } = string.Empty;
    public int AssignedTasks { get; set; }
    public int CompletedTasks { get; set; }
    public int LateTasks { get; set; }
    public decimal CompletionRate { get; set; }
    public decimal PriorityScore { get; set; }
}

public sealed class StatusChartDto
{
    public int TodoCount { get; set; }
    public int InProgressCount { get; set; }
    public int DoneCount { get; set; }
}

public sealed class DashboardDto
{
    public ProjectHealthDto ProjectHealth { get; set; } = new();
    public StatusChartDto StatusChart { get; set; } = new();
    public IReadOnlyList<MemberPerformanceDto> MemberPerformance { get; set; } = Array.Empty<MemberPerformanceDto>();
}

