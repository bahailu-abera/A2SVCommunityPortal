using Application.Features.ApplicationEntity.Dto;
using Application.Features.Contests.Dto;
using Application.Features.Waitlist.Dto;
using AutoMapper;
using Domain;
namespace Application.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            #region contest mapping  
            CreateMap<Contest, ContestDto>().ReverseMap();
            CreateMap<Contest, UpdateContestDto>().ReverseMap();
            CreateMap<Contest, CreateContestDto>().ReverseMap();
            #endregion contest

            #region Application mapping  
            CreateMap<ApplicationEntity, ApplicationDto>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
                .ReverseMap();

            CreateMap<ApplicationEntity, UpdateApplicationDto>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
                .ReverseMap();

            CreateMap<ApplicationEntity, CreateApplicationDto>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
                .ReverseMap();
            #endregion Application mapping


            #region contest mapping  
            CreateMap<Waitlist, WaitlistDto>().ReverseMap();
            CreateMap<Waitlist, UpdateWaitlistDto>().ReverseMap();
            CreateMap<Waitlist, CreateWaitlistDto>().ReverseMap();
            #endregion contest
        }
    }
}
