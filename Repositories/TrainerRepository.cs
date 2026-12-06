using Microsoft.EntityFrameworkCore;
using MVC_S2.Data;
using MVC_S2.Interfaces;
using MVC_S2.Models;

namespace MVC_S2.Repositories;

public class TrainerRepository(GymDbContext context) : ITrainerRepository
{
    public Task<List<Trainer>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return context.Trainers
            .AsNoTracking()
            .Include(trainer => trainer.Sessions)
            .OrderBy(trainer => trainer.Name)
            .ToListAsync(cancellationToken);
    }

    public Task<Trainer?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return context.Trainers
            .Include(trainer => trainer.Sessions)
            .SingleOrDefaultAsync(trainer => trainer.Id == id, cancellationToken);
    }

    public Task<bool> EmailExistsAsync(string email, int? excludedId = null, CancellationToken cancellationToken = default)
    {
        return context.Trainers.AnyAsync(trainer =>
            trainer.Email == email && (!excludedId.HasValue || trainer.Id != excludedId.Value), cancellationToken);
    }

    public Task<bool> PhoneExistsAsync(string phone, int? excludedId = null, CancellationToken cancellationToken = default)
    {
        return context.Trainers.AnyAsync(trainer =>
            trainer.Phone == phone && (!excludedId.HasValue || trainer.Id != excludedId.Value), cancellationToken);
    }

    public Task AddAsync(Trainer trainer, CancellationToken cancellationToken = default)
    {
        return context.Trainers.AddAsync(trainer, cancellationToken).AsTask();
    }

    public void Remove(Trainer trainer) => context.Trainers.Remove(trainer);

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        context.SaveChangesAsync(cancellationToken);
}
