using System.ComponentModel.DataAnnotations;
using AcademicProjectManager.Domain.Enums;

namespace AcademicProjectManager.Domain.Entities;

public sealed class ProjectTask
{
    public int Id { get; set; }

    [Required, StringLength(160)]
    public string Title { get; set; } = string.Empty;

    [StringLength(4000)]
    public string? Description { get; set; }

    [Required]
    public WorkStatus Status { get; set; } = WorkStatus.Todo;

    [Required]
    public DateOnly DueDate { get; set; }

    [Required]
    public int ProjectId { get; set; }

    public Project? Project { get; set; }

    public int? MemberId { get; set; }

    public Member? Member { get; set; }
}

