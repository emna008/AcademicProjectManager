using AcademicProjectManager.Application.Contracts.Dtos;

namespace AcademicProjectManager.Application.Contracts.Services;

public interface IProjectService
{
    Task<IReadOnlyList<ProjectDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<ProjectDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<int> CreateAsync(ProjectDto dto, CancellationToken cancellationToken = default);
    Task UpdateAsync(ProjectDto dto, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}

