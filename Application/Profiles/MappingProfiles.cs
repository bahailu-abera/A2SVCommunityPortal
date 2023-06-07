using Application.Features.Contests.Dto;
using AutoMapper;
using Domain;

namespace Application.Profiles
{
    public class MappingProfiles:Profile
    {
        public MappingProfiles()
        {
            #region contest mapping  
            CreateMap<Contest, ContestDto>().ReverseMap();
            CreateMap<Contest, UpdateContestDto>().ReverseMap();
            CreateMap<Contest, CreateContestDto>().ReverseMap();
            #endregion contest
        }
    }
}
