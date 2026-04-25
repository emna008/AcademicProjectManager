using AcademicProjectManager.Application.Contracts.Dtos;

namespace AcademicProjectManager.Application.Contracts.Services;

public interface ITaskService
{
    Task<IReadOnlyList<TaskDto>> GetFilteredAsync(TaskFilterDto filter, CancellationToken cancellationToken = default);
    Task<TaskDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<int> CreateAsync(TaskDto dto, CancellationToken cancellationToken = default);
    Task UpdateAsync(TaskDto dto, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    Task<int> GetLateTasksCountAsync(CancellationToken cancellationToken = default);
}

