using Application.Features.Contests.Dto;
using Application.Features.Groups.Dto;
using Application.Features.Notifications.Dto;
using AutoMapper;
using Domain;

namespace Application.Profiles
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            #region contest mapping  
            CreateMap<Contest, ContestDto>().ReverseMap();
            CreateMap<Contest, UpdateContestDto>().ReverseMap();
            CreateMap<Contest, CreateContestDto>().ReverseMap();
            #endregion contest

            #region notification mapping  
            CreateMap<Notification, NotificationDto>().ReverseMap();
            CreateMap<Notification, UpdateNotificationDto>().ReverseMap();
            CreateMap<Notification, CreateNotificationDto>().ReverseMap();
            // CreateMap<Task<IEnumerable<Notification>>, List<NotificationDto>>().ReverseMap();
            #endregion notification

            #region group mapping  
            CreateMap<Group, GroupDto>().ReverseMap();
            CreateMap<Group, UpdateGroupDto>().ReverseMap();
            CreateMap<Group, CreateGroupDto>().ReverseMap();
            // CreateMap<Task<IEnumerable<Notification>>, List<NotificationDto>>().ReverseMap();
            #endregion group
        }
    }
}
