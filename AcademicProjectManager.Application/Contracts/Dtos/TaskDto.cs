using System.ComponentModel.DataAnnotations;
using AcademicProjectManager.Domain.Enums;

namespace AcademicProjectManager.Application.Contracts.Dtos;

public sealed class TaskDto
{
    public int Id { get; set; }

    [Required, StringLength(160)]
    public string Title { get; set; } = string.Empty;

    [StringLength(4000)]
    public string? Description { get; set; }

    [Required]
    public WorkStatus Status { get; set; } = WorkStatus.Todo;

    [Required]
    public DateOnly DueDate { get; set; } = DateOnly.FromDateTime(DateTime.Today.AddDays(7));

    [Required]
    public int ProjectId { get; set; }

    public int? MemberId { get; set; }

    public string? ProjectName { get; set; }
    public string? MemberName { get; set; }
    public bool IsLate { get; set; }
}

