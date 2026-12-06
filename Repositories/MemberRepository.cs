using Microsoft.EntityFrameworkCore;
using MVC_S2.Data;
using MVC_S2.Interfaces;
using MVC_S2.Models;

namespace MVC_S2.Repositories;

public class MemberRepository(GymDbContext context) : IMemberRepository
{
    public Task<List<Member>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return context.Members
            .AsNoTracking()
            .Include(member => member.Memberships)
            .ThenInclude(membership => membership.Plan)
            .OrderBy(member => member.Name)
            .ToListAsync(cancellationToken);
    }

    public Task<Member?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return context.Members
            .Include(member => member.Memberships)
            .ThenInclude(membership => membership.Plan)
            .SingleOrDefaultAsync(member => member.Id == id, cancellationToken);
    }

    public Task<bool> EmailExistsAsync(string email, int? excludedId = null, CancellationToken cancellationToken = default)
    {
        return context.Members.AnyAsync(member =>
            member.Email == email && (!excludedId.HasValue || member.Id != excludedId.Value), cancellationToken);
    }

    public Task<bool> PhoneExistsAsync(string phone, int? excludedId = null, CancellationToken cancellationToken = default)
    {
        return context.Members.AnyAsync(member =>
            member.Phone == phone && (!excludedId.HasValue || member.Id != excludedId.Value), cancellationToken);
    }

    public Task AddAsync(Member member, CancellationToken cancellationToken = default)
    {
        return context.Members.AddAsync(member, cancellationToken).AsTask();
    }

    public void Remove(Member member) => context.Members.Remove(member);

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        context.SaveChangesAsync(cancellationToken);
}
