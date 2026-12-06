using MVC_S2.ViewModels;
using MVC_S2.Services;

namespace MVC_S2.Interfaces;

public interface IPlanService
{
    Task<List<PlanViewModel>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<UpdatePlanViewModel?> GetForEditAsync(int id, CancellationToken cancellationToken = default);
    Task<OperationResult> UpdateAsync(int id, UpdatePlanViewModel model, CancellationToken cancellationToken = default);
    Task<OperationResult> ToggleStatusAsync(int id, CancellationToken cancellationToken = default);
}
