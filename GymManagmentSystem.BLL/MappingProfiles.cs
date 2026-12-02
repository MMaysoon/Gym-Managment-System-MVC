using AutoMapper;
using GymManagementBLL.ViewModels.MembershipViewModels;
using GymManagementSystem.BLL.ViewModels.PlanViewModels;
using GymManagementSystem.BLL.ViewModels.SessionViewModels;
using GymManagementSystem.BLL.ViewModels.TrainerViewModels;
using GymManagmentSystem.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.BLL
{
    public class MappingProfiles : Profile
    {
        public MappingProfiles()
        {
            CreateMap<Session, SessionViewModel>()
                .ForMember(d => d.CategoryName,
                    o => o.MapFrom(s => s.Category != null ? s.Category.CategoryName : ""))

                .ForMember(d => d.TrainerName,
                    o => o.MapFrom(s => s.Trainer != null ? s.Trainer.Name : ""))

                .ForMember(d => d.AvailableSlots, o => o.Ignore());

            CreateMap<CreateSessionViewModel, Session>();
            CreateMap<UpdateSessionViewModel, Session>().ReverseMap();

            // Dropdowns
            CreateMap<Trainer, TrainerSelectViewModel>();
            CreateMap<Category, CategorySelectViewModel>();

            CreateMap<Plan, PlanViewModel>()
                .ForMember(destination => destination.PlanName, options => options.MapFrom(source => source.Name))
                .ForMember(destination => destination.DurationDays, options => options.MapFrom(source => source.DurationInDays));
            CreateMap<Plan, UpdatePlanViewModel>()
                .ForMember(destination => destination.PlanName, options => options.MapFrom(source => source.Name))
                .ForMember(destination => destination.DurationDays, options => options.MapFrom(source => source.DurationInDays))
                .ReverseMap()
                .ForMember(destination => destination.Name, options => options.MapFrom(source => source.PlanName))
                .ForMember(destination => destination.DurationInDays, options => options.MapFrom(source => source.DurationDays));
            CreateMap<Plan, PlanSelectListViewModel>();
            CreateMap<Member, MemberSelectListViewModel>();
            CreateMap<MemberShip, MemberShipViewModel>()
                .ForMember(destination => destination.MemberName, options => options.MapFrom(source => source.Member.Name))
                .ForMember(destination => destination.PlanName, options => options.MapFrom(source => source.Plan.Name))
                .ForMember(destination => destination.StartDate, options => options.MapFrom(source => source.CreatedAt));

            CreateMap<Trainer, TrainerViewModel>()
                .ForMember(destination => destination.Address,
                    options => options.MapFrom(source =>
                        $"{source.Address.BuildingNumber}-{source.Address.street}-{source.Address.City}"))
                .ForMember(destination => destination.Specialties, options => options.MapFrom(source => source.speciality));
            CreateMap<CreateTrainerViewModel, Trainer>()
                .ForMember(destination => destination.Address, options => options.MapFrom(source => new Address
                {
                    BuildingNumber = source.BuildingNumber,
                    street = source.Street,
                    City = source.City
                }))
                .ForMember(destination => destination.speciality, options => options.MapFrom(source => source.Specialties));
            CreateMap<Trainer, TrainerToUpdateViewModel>()
                .ForMember(destination => destination.BuildingNumber, options => options.MapFrom(source => source.Address.BuildingNumber))
                .ForMember(destination => destination.Street, options => options.MapFrom(source => source.Address.street))
                .ForMember(destination => destination.City, options => options.MapFrom(source => source.Address.City))
                .ForMember(destination => destination.Specialties, options => options.MapFrom(source => source.speciality));
            CreateMap<TrainerToUpdateViewModel, Trainer>()
                .ForPath(destination => destination.Address.BuildingNumber, options => options.MapFrom(source => source.BuildingNumber))
                .ForPath(destination => destination.Address.street, options => options.MapFrom(source => source.Street))
                .ForPath(destination => destination.Address.City, options => options.MapFrom(source => source.City))
                .ForMember(destination => destination.speciality, options => options.MapFrom(source => source.Specialties));
        }
    }
}
