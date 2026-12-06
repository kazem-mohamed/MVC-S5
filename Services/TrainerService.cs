using AutoMapper;
using MVC_S2.Interfaces;
using MVC_S2.Models;
using MVC_S2.ViewModels;

namespace MVC_S2.Services;

public class TrainerService(ITrainerRepository repository, IMapper mapper) : ITrainerService
{
    public async Task<List<TrainerViewModel>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        List<Trainer> trainers = await repository.GetAllAsync(cancellationToken);
        return mapper.Map<List<TrainerViewModel>>(trainers);
    }

    public async Task<TrainerDetailsViewModel?> GetDetailsAsync(int id, CancellationToken cancellationToken = default)
    {
        Trainer? trainer = await repository.GetByIdAsync(id, cancellationToken);
        return trainer is null ? null : mapper.Map<TrainerDetailsViewModel>(trainer);
    }

    public async Task<UpdateTrainerViewModel?> GetForEditAsync(int id, CancellationToken cancellationToken = default)
    {
        Trainer? trainer = await repository.GetByIdAsync(id, cancellationToken);
        if (trainer is null)
        {
            return null;
        }

        return new UpdateTrainerViewModel
        {
            Name = trainer.Name,
            DateOfBirthText = trainer.DateOfBirth.ToString("dd/MM/yyyy"),
            GenderText = trainer.Gender.ToString(),
            Email = trainer.Email,
            Phone = trainer.Phone,
            Specialty = trainer.Specialty,
            BuildingNumber = trainer.Address.BuildingNumber,
            Street = trainer.Address.Street,
            City = trainer.Address.City
        };
    }

    public async Task<OperationResult> CreateAsync(CreateTrainerViewModel model, CancellationToken cancellationToken = default)
    {
        if (await repository.EmailExistsAsync(model.Email, cancellationToken: cancellationToken))
        {
            return OperationResult.DuplicateEmail;
        }

        if (await repository.PhoneExistsAsync(model.Phone, cancellationToken: cancellationToken))
        {
            return OperationResult.DuplicatePhone;
        }

        Trainer trainer = mapper.Map<Trainer>(model);
        trainer.HireDate = DateTime.UtcNow;
        await repository.AddAsync(trainer, cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);
        return OperationResult.Success;
    }

    public async Task<OperationResult> UpdateAsync(int id, UpdateTrainerViewModel model, CancellationToken cancellationToken = default)
    {
        Trainer? trainer = await repository.GetByIdAsync(id, cancellationToken);
        if (trainer is null)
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

        mapper.Map(model, trainer);
        trainer.Address.BuildingNumber = model.BuildingNumber;
        trainer.Address.Street = model.Street;
        trainer.Address.City = model.City;
        await repository.SaveChangesAsync(cancellationToken);
        return OperationResult.Success;
    }

    public async Task<OperationResult> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        Trainer? trainer = await repository.GetByIdAsync(id, cancellationToken);
        if (trainer is null)
        {
            return OperationResult.NotFound;
        }

        if (trainer.Sessions.Any(session => session.StartDate > DateTime.UtcNow))
        {
            return OperationResult.Blocked;
        }

        repository.Remove(trainer);
        await repository.SaveChangesAsync(cancellationToken);
        return OperationResult.Success;
    }
}
