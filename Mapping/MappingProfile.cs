using AutoMapper;
using MVC_S2.Models;
using MVC_S2.ViewModels;

namespace MVC_S2.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Plan, PlanViewModel>();
        CreateMap<Plan, UpdatePlanViewModel>();
        CreateMap<UpdatePlanViewModel, Plan>()
            .ForMember(destination => destination.Id, options => options.Ignore())
            .ForMember(destination => destination.Name, options => options.Ignore())
            .ForMember(destination => destination.IsActive, options => options.Ignore())
            .ForMember(destination => destination.Memberships, options => options.Ignore());

        CreateMap<Member, MemberViewModel>()
            .ForMember(destination => destination.Gender, options => options.MapFrom(source => source.Gender.ToString()))
            .ForMember(destination => destination.PlanName, options => options.MapFrom(source =>
                source.Memberships.OrderByDescending(membership => membership.EndDate)
                    .Select(membership => membership.Plan.Name).FirstOrDefault()))
            .ForMember(destination => destination.MembershipStatus, options => options.MapFrom(source =>
                source.Memberships.OrderByDescending(membership => membership.EndDate)
                    .Select(membership => membership.EndDate > DateTime.UtcNow ? "Active" : "Expired")
                    .FirstOrDefault()));

        CreateMap<Member, MemberDetailsViewModel>()
            .IncludeBase<Member, MemberViewModel>()
            .ForMember(destination => destination.DateOfBirth, options => options.MapFrom(source => source.DateOfBirth.ToString("dd/MM/yyyy")))
            .ForMember(destination => destination.Address, options => options.MapFrom(source => FormatAddress(source.Address)))
            .ForMember(destination => destination.JoinDate, options => options.MapFrom(source => source.JoinDate.ToString("dd/MM/yyyy")));

        CreateMap<CreateMemberViewModel, Member>()
            .ForMember(destination => destination.Address, options => options.MapFrom(source => new Address
            {
                BuildingNumber = source.BuildingNumber,
                Street = source.Street,
                City = source.City
            }))
            .ForMember(destination => destination.Id, options => options.Ignore())
            .ForMember(destination => destination.JoinDate, options => options.Ignore())
            .ForMember(destination => destination.Photo, options => options.Ignore())
            .ForMember(destination => destination.Memberships, options => options.Ignore());

        CreateMap<UpdateMemberViewModel, Member>()
            .ForMember(destination => destination.Address, options => options.Ignore())
            .ForMember(destination => destination.Id, options => options.Ignore())
            .ForMember(destination => destination.Name, options => options.Ignore())
            .ForMember(destination => destination.DateOfBirth, options => options.Ignore())
            .ForMember(destination => destination.Gender, options => options.Ignore())
            .ForMember(destination => destination.JoinDate, options => options.Ignore())
            .ForMember(destination => destination.Photo, options => options.Ignore())
            .ForMember(destination => destination.Memberships, options => options.Ignore());

        CreateMap<Trainer, TrainerViewModel>()
            .ForMember(destination => destination.Specialty, options => options.MapFrom(source => source.Specialty.ToString()));

        CreateMap<Trainer, TrainerDetailsViewModel>()
            .IncludeBase<Trainer, TrainerViewModel>()
            .ForMember(destination => destination.DateOfBirth, options => options.MapFrom(source => source.DateOfBirth.ToString("dd/MM/yyyy")))
            .ForMember(destination => destination.Gender, options => options.MapFrom(source => source.Gender.ToString()))
            .ForMember(destination => destination.Address, options => options.MapFrom(source => FormatAddress(source.Address)))
            .ForMember(destination => destination.HireDate, options => options.MapFrom(source => source.HireDate.ToString("dd/MM/yyyy")));

        CreateMap<CreateTrainerViewModel, Trainer>()
            .ForMember(destination => destination.Address, options => options.MapFrom(source => new Address
            {
                BuildingNumber = source.BuildingNumber,
                Street = source.Street,
                City = source.City
            }))
            .ForMember(destination => destination.Id, options => options.Ignore())
            .ForMember(destination => destination.HireDate, options => options.Ignore())
            .ForMember(destination => destination.Sessions, options => options.Ignore());

        CreateMap<UpdateTrainerViewModel, Trainer>()
            .ForMember(destination => destination.Address, options => options.Ignore())
            .ForMember(destination => destination.Id, options => options.Ignore())
            .ForMember(destination => destination.Name, options => options.Ignore())
            .ForMember(destination => destination.DateOfBirth, options => options.Ignore())
            .ForMember(destination => destination.Gender, options => options.Ignore())
            .ForMember(destination => destination.HireDate, options => options.Ignore())
            .ForMember(destination => destination.Sessions, options => options.Ignore());
    }

    private static string FormatAddress(Address address) =>
        $"{address.BuildingNumber} - {address.Street} - {address.City}";
}
