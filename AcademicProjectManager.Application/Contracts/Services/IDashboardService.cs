using AcademicProjectManager.Application.Contracts.Dtos;

namespace AcademicProjectManager.Application.Contracts.Services;

public interface IDashboardService
{
    Task<DashboardDto> GetDashboardAsync(CancellationToken cancellationToken = default);
}

