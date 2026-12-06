using MVC_S2.Models;

namespace MVC_S2.Interfaces;

public interface ITrainerRepository
{
    Task<List<Trainer>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Trainer?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<bool> EmailExistsAsync(string email, int? excludedId = null, CancellationToken cancellationToken = default);
    Task<bool> PhoneExistsAsync(string phone, int? excludedId = null, CancellationToken cancellationToken = default);
    Task AddAsync(Trainer trainer, CancellationToken cancellationToken = default);
    void Remove(Trainer trainer);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
