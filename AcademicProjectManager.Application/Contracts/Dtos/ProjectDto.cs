using System.ComponentModel.DataAnnotations;

namespace AcademicProjectManager.Application.Contracts.Dtos;

public sealed class ProjectDto
{
    public int Id { get; set; }

    [Required, StringLength(120)]
    public string Name { get; set; } = string.Empty;

    [StringLength(2000)]
    public string? Description { get; set; }

    [Required]
    public DateOnly StartDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    public DateOnly? EndDate { get; set; }
}

