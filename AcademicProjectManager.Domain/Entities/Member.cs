using System.ComponentModel.DataAnnotations;

namespace AcademicProjectManager.Domain.Entities;

public sealed class Member
{
    public int Id { get; set; }

    [Required, StringLength(120)]
    public string Name { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(256)]
    public string Email { get; set; } = string.Empty;

    public ICollection<ProjectTask> AssignedTasks { get; set; } = new List<ProjectTask>();
}

