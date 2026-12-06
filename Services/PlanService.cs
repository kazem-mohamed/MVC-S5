using AutoMapper;
using MVC_S2.Interfaces;
using MVC_S2.Models;
using MVC_S2.ViewModels;

namespace MVC_S2.Services;

public class PlanService(IPlanRepository repository, IMapper mapper) : IPlanService
{
    public async Task<List<PlanViewModel>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        List<Plan> plans = await repository.GetAllAsync(cancellationToken);
        return mapper.Map<List<PlanViewModel>>(plans);
    }

    public async Task<UpdatePlanViewModel?> GetForEditAsync(int id, CancellationToken cancellationToken = default)
    {
        Plan? plan = await repository.GetByIdAsync(id, cancellationToken);
        return plan is null ? null : mapper.Map<UpdatePlanViewModel>(plan);
    }

    public async Task<OperationResult> UpdateAsync(int id, UpdatePlanViewModel model, CancellationToken cancellationToken = default)
    {
        Plan? plan = await repository.GetByIdAsync(id, cancellationToken);
        if (plan is null)
        {
            return OperationResult.NotFound;
        }

        mapper.Map(model, plan);
        await repository.SaveChangesAsync(cancellationToken);
        return OperationResult.Success;
    }

    public async Task<OperationResult> ToggleStatusAsync(int id, CancellationToken cancellationToken = default)
    {
        Plan? plan = await repository.GetByIdAsync(id, cancellationToken);
        if (plan is null)
        {
            return OperationResult.NotFound;
        }

        plan.IsActive = !plan.IsActive;
        await repository.SaveChangesAsync(cancellationToken);
        return OperationResult.Success;
    }
}
