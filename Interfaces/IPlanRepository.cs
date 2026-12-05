using MVC_S2.Models;

namespace MVC_S2.Interfaces;

public interface IPlanRepository
{
    Task<List<Plan>> GetActiveAsync(CancellationToken cancellationToken = default);
    Task<Plan?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
