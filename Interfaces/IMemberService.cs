using MVC_S2.ViewModels;
using MVC_S2.Services;

namespace MVC_S2.Interfaces;

public interface IMemberService
{
    Task<List<MemberViewModel>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<MemberDetailsViewModel?> GetDetailsAsync(int id, CancellationToken cancellationToken = default);
    Task<CreateMemberViewModel?> GetForCreateAsync();
    Task<UpdateMemberViewModel?> GetForEditAsync(int id, CancellationToken cancellationToken = default);
    Task<OperationResult> CreateAsync(CreateMemberViewModel model, CancellationToken cancellationToken = default);
    Task<OperationResult> UpdateAsync(int id, UpdateMemberViewModel model, CancellationToken cancellationToken = default);
    Task<OperationResult> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
