using AcademicProjectManager.Domain.Enums;

namespace AcademicProjectManager.Application.Contracts.Dtos;

public sealed class TaskFilterDto
{
    public string? SearchTitle { get; set; }
    public WorkStatus? Status { get; set; }
    public int? ProjectId { get; set; }
    public int? MemberId { get; set; }
}

