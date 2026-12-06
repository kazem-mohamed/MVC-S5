using MVC_S2.ViewModels;
using MVC_S2.Services;

namespace MVC_S2.Interfaces;

public interface ITrainerService
{
    Task<List<TrainerViewModel>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<TrainerDetailsViewModel?> GetDetailsAsync(int id, CancellationToken cancellationToken = default);
    Task<UpdateTrainerViewModel?> GetForEditAsync(int id, CancellationToken cancellationToken = default);
    Task<OperationResult> CreateAsync(CreateTrainerViewModel model, CancellationToken cancellationToken = default);
    Task<OperationResult> UpdateAsync(int id, UpdateTrainerViewModel model, CancellationToken cancellationToken = default);
    Task<OperationResult> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
