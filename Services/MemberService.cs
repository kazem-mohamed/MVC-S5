using AutoMapper;
using MVC_S2.Interfaces;
using MVC_S2.Models;
using MVC_S2.ViewModels;

namespace MVC_S2.Services;

public class MemberService(IMemberRepository repository, IMapper mapper) : IMemberService
{
    public async Task<List<MemberViewModel>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        List<Member> members = await repository.GetAllAsync(cancellationToken);
        return mapper.Map<List<MemberViewModel>>(members);
    }

    public async Task<MemberDetailsViewModel?> GetDetailsAsync(int id, CancellationToken cancellationToken = default)
    {
        Member? member = await repository.GetByIdAsync(id, cancellationToken);
        return member is null ? null : mapper.Map<MemberDetailsViewModel>(member);
    }

    public Task<CreateMemberViewModel?> GetForCreateAsync() => Task.FromResult<CreateMemberViewModel?>(new());

    public async Task<UpdateMemberViewModel?> GetForEditAsync(int id, CancellationToken cancellationToken = default)
    {
        Member? member = await repository.GetByIdAsync(id, cancellationToken);
        if (member is null)
        {
            return null;
        }

        return new UpdateMemberViewModel
        {
            Name = member.Name,
            DateOfBirthText = member.DateOfBirth.ToString("dd/MM/yyyy"),
            GenderText = member.Gender.ToString(),
            Email = member.Email,
            Phone = member.Phone,
            BuildingNumber = member.Address.BuildingNumber,
            Street = member.Address.Street,
            City = member.Address.City
        };
    }

    public async Task<OperationResult> CreateAsync(CreateMemberViewModel model, CancellationToken cancellationToken = default)
    {
        if (await repository.EmailExistsAsync(model.Email, cancellationToken: cancellationToken))
        {
            return OperationResult.DuplicateEmail;
        }

        if (await repository.PhoneExistsAsync(model.Phone, cancellationToken: cancellationToken))
        {
            return OperationResult.DuplicatePhone;
        }

        Member member = mapper.Map<Member>(model);
        member.JoinDate = DateTime.UtcNow;
        await repository.AddAsync(member, cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);
        return OperationResult.Success;
    }

    public async Task<OperationResult> UpdateAsync(int id, UpdateMemberViewModel model, CancellationToken cancellationToken = default)
    {
        Member? member = await repository.GetByIdAsync(id, cancellationToken);
        if (member is null)
        {
            return OperationResult.NotFound;
        }

        if (await repository.EmailExistsAsync(model.Email, id, cancellationToken))
        {
            return OperationResult.DuplicateEmail;
        }

        if (await repository.PhoneExistsAsync(model.Phone, id, cancellationToken))
        {
            return OperationResult.DuplicatePhone;
        }

        mapper.Map(model, member);
        member.Address.BuildingNumber = model.BuildingNumber;
        member.Address.Street = model.Street;
        member.Address.City = model.City;
        await repository.SaveChangesAsync(cancellationToken);
        return OperationResult.Success;
    }

    public async Task<OperationResult> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        Member? member = await repository.GetByIdAsync(id, cancellationToken);
        if (member is null)
        {
            return OperationResult.NotFound;
        }

        if (member.Memberships.Any(membership => membership.EndDate > DateTime.UtcNow))
        {
            return OperationResult.Blocked;
        }

        repository.Remove(member);
        await repository.SaveChangesAsync(cancellationToken);
        return OperationResult.Success;
    }
}
