using AutoMapper;
using GymManagement.Entities;
using GymManagement.ViewModels.Members;
using GymManagement.ViewModels.Trainers;

namespace GymManagement.Profiles
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            MapMember();
            MapTrainer();
        }

        private void MapMember()
        {
            CreateMap<Member, MemberViewModel>()
                    .ForMember(dest =>dest.Gender,opt => opt.MapFrom(src=>src.Gender.ToString()));

            CreateMap<Member,MemberDetailsViewModel>()
                .ForMember(dest =>dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()))
                .ForMember(dest =>dest.DateOfBirth, opt => opt.MapFrom(src => src.DateOfBirth.ToShortDateString()))
                .ForMember(dest =>dest.Address, opt => opt.MapFrom(src => $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}"));
        }

        private void MapTrainer()
        {
            CreateMap<Trainer, TrainerViewModel>()
                .ForMember(dest => dest.Specialty, opt => opt.MapFrom(src => src.Specialties.ToString()))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}"));

            CreateMap<Trainer, TrainerDetailsViewModel>()
                .ForMember(dest => dest.Specialty, opt => opt.MapFrom(src => src.Specialties.ToString()))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}"))
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()))
                .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.DateOfBirth.ToShortDateString()))
                .ForMember(dest => dest.HireDate, opt => opt.MapFrom(src => src.HireDate.ToString("dd MMM yyyy")));
        }
    }
}
