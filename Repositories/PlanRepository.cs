using Microsoft.EntityFrameworkCore;
using MVC_S2.Data;
using MVC_S2.Interfaces;
using MVC_S2.Models;

namespace MVC_S2.Repositories;

public class PlanRepository(GymDbContext context) : IPlanRepository
{
    public Task<List<Plan>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return context.Plans
            .AsNoTracking()
            .OrderBy(plan => plan.Price)
            .ToListAsync(cancellationToken);
    }

    public Task<List<Plan>> GetActiveAsync(CancellationToken cancellationToken = default)
    {
        return context.Plans
            .AsNoTracking()
            .Where(plan => plan.IsActive)
            .OrderBy(plan => plan.Price)
            .ToListAsync(cancellationToken);
    }

    public async Task<Plan?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await context.Plans.FindAsync([id], cancellationToken);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return context.SaveChangesAsync(cancellationToken);
    }
}
