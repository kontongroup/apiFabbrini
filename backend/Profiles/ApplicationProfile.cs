using AutoMapper;

namespace backend.Profiles
{
    public class ApplicationProfile : Profile
    {
        public ApplicationProfile()
        {
            //// Appointment mappings
            //CreateMap<Appointment, AppointmentDto>()
            //    .ForMember(dest => dest.Doctor, opt => opt.MapFrom(src => src.Doctor))
            //    .ForMember(dest => dest.Patient, opt => opt.MapFrom(src => src.Patient));

            //CreateMap<AppointmentCreateDto, Appointment>();

            //CreateMap<AppointmentUpdateDto, Appointment>()
            //    .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

            //// User mappings
            //CreateMap<AppUser, UserDto>()
            //    .ForMember(dest => dest.Specialty, opt => opt.MapFrom(src => src.Specialty));

            //// Specialty mappings
            //CreateMap<Specialty, SpecialtyDto>();
        }
    }
}