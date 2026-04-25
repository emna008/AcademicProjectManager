using System.ComponentModel.DataAnnotations;

namespace AcademicProjectManager.Application.Contracts.Dtos;

public sealed class MemberDto
{
    public int Id { get; set; }

    [Required, StringLength(120)]
    public string Name { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(256)]
    public string Email { get; set; } = string.Empty;
}

