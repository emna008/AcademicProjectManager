using AcademicProjectManager.Application.Contracts.Dtos;

namespace AcademicProjectManager.Application.Contracts.Services;

public interface IMemberService
{
    Task<IReadOnlyList<MemberDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<MemberDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<int> CreateAsync(MemberDto dto, CancellationToken cancellationToken = default);
    Task UpdateAsync(MemberDto dto, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}

