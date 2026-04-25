using AcademicProjectManager.Application.Contracts.Dtos;
using AcademicProjectManager.Application.Contracts.Services;
using AcademicProjectManager.Domain.Entities;
using AcademicProjectManager.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AcademicProjectManager.Infrastructure.Services;

public sealed class MemberService(AppDbContext dbContext) : IMemberService
{
    public async Task<IReadOnlyList<MemberDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.Members
            .AsNoTracking()
            .OrderBy(m => m.Name)
            .Select(m => new MemberDto
            {
                Id = m.Id,
                Name = m.Name,
                Email = m.Email
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<MemberDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await dbContext.Members
            .AsNoTracking()
            .Where(m => m.Id == id)
            .Select(m => new MemberDto
            {
                Id = m.Id,
                Name = m.Name,
                Email = m.Email
            })
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<int> CreateAsync(MemberDto dto, CancellationToken cancellationToken = default)
    {
        var member = new Member
        {
            Name = dto.Name.Trim(),
            Email = dto.Email.Trim().ToLowerInvariant()
        };

        dbContext.Members.Add(member);
        await dbContext.SaveChangesAsync(cancellationToken);
        return member.Id;
    }

    public async Task UpdateAsync(MemberDto dto, CancellationToken cancellationToken = default)
    {
        var member = await dbContext.Members.FirstOrDefaultAsync(m => m.Id == dto.Id, cancellationToken)
            ?? throw new InvalidOperationException($"Member {dto.Id} not found.");

        member.Name = dto.Name.Trim();
        member.Email = dto.Email.Trim().ToLowerInvariant();
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var member = await dbContext.Members.FirstOrDefaultAsync(m => m.Id == id, cancellationToken);
        if (member is null)
        {
            return;
        }

        dbContext.Members.Remove(member);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}

