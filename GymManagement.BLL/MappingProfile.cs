using AutoMapper;
using GymManagement.BLL.ViewModels.BookingViewModel;
using GymManagement.BLL.ViewModels.MembershipViewModels;
using GymManagement.BLL.ViewModels.MemberViewModels;
using GymManagement.BLL.ViewModels.PlanViewModels;
using GymManagement.BLL.ViewModels.SessionViewModels;
using GymManagement.DAL.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.BLL
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
           MapMember();
           MapSession();
           MapPlan();
           MapMembership();
           MapBooking();
        }
        private void MapMember()
        {
            CreateMap<Member, MemberViewModel>()
               .ForMember(dest => dest.Address, opt => opt.MapFrom(src => $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}"))
               .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.DateOfBirth.ToShortDateString()));

            CreateMap<HealthRecord, HealthRecordViewModel>().ReverseMap();
            CreateMap<Member, MemberToUpdateViewModel>()
                .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
                .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City));

            CreateMap<MemberToUpdateViewModel, Member>()
                .ForMember(dest => dest.Name, opt => opt.Ignore())
                //.ForMember(dest => dest.Photo, opt => opt.Ignore())
                .ForMember(dest=> dest.Photo, opt=>opt.MapFrom(src=>src.PhotoFile))
                //.ForMember(dest=>dest.Address,opt=>opt.MapFrom(src=>src))
                .AfterMap((src, dest) =>
                {
                    dest.Address.BuildingNumber = src.BuildingNumber;
                    dest.Address.Street = src.Street;
                    dest.Address.City = src.City;
                });
            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address
                {
                    BuildingNumber = src.BuildingNumber,
                    Street = src.Street,
                    City = src.City
                }))
                .ForMember(dest => dest.HealthRecord, opt => opt.MapFrom(src => new HealthRecord
                {
                    Height = src.HealthRecordViewModel.Height,
                    Weight = src.HealthRecordViewModel.Weight,
                    BloodType = src.HealthRecordViewModel.BloodType,
                    Note = src.HealthRecordViewModel.Note
                }));
        }

        private void MapSession()
        {
            CreateMap<CreateSessionViewModel, Session>();
            CreateMap<Trainer, TrainerSelectViewModel>();
            CreateMap<Category, CategorySelectViewModel>()
                .ForMember(dest=>dest.CategoryName, opt=>opt.MapFrom(src=>src.Name));
            CreateMap<Session, SessionViewModel>()
                .ForMember(dest=>dest.TrainerName, opt=>opt.MapFrom(src=>src.Trainer.Name))
                .ForMember(dest=>dest.CategoryName, opt=>opt.MapFrom(src=>src.Category.Name));
            CreateMap<Session, UpdateSessionViewModel>().ReverseMap();
        }

        private void MapPlan()
        {
            CreateMap<Plan, PlanToUpdateViewModel>()
                .ForMember(dest=>dest.PlanName, opt=>opt.MapFrom(src=>src.Name))
                .ReverseMap();
        }

        private void MapMembership()
        {
            CreateMap<Membership, MembershipViewModel>()
                .ForMember(dest => dest.MemberName, opt => opt.MapFrom(src => src.Member.Name))
                .ForMember(dest => dest.PlanName, opt => opt.MapFrom(src => src.Plan.Name))
                .ForMember(dest => dest.StartDate, opt=>opt.MapFrom(src=>src.CreatedAt));

            CreateMap<CreateMembershipViewModel, Membership>();

            CreateMap<Member, MemberSelectListViewModel>();
            CreateMap<Plan, PlanSelectListViewModel>();
        }

        private void MapBooking()
        {
            CreateMap<CreateBookingViewModel, Booking>();
        }
    }
}
