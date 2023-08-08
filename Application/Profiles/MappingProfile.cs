using Application.Common;
using Application.Features.Announcements.Dtos;
using Application.Features.ApplicationEntities.Dtos;
using Application.Features.Contests.Dtos;
using Application.Features.Divisions.Dtos;
using Application.Features.Groups.Dtos;
using Application.Features.Notifications.Dtos;
using Application.Features.Profiles.Dtos;
using Application.Features.Resources.Dtos;
using Application.Features.Standings.Dtos;
using Application.Features.Steps.Dtos;
using Application.Features.SubSteps.Dtos;
using Application.Features.Waitlists.Dtos;
using AutoMapper;
using Domain.Entities;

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
            CreateMap<Contest, ContestDetailDto>();
            #endregion

            #region UserProfile Mappings
            CreateMap<UserProfile, UserProfileDto>()
                .ForMember(o => o.Cv, o => o.MapFrom(o => o.Cv != null ? o.Cv.Url : null))
                .ForMember(
                    o => o.ProfilePicture,
                    o => o.MapFrom(o => o.ProfilePicture != null ? o.ProfilePicture.Url : null)
                );

            CreateMap<UpdateUserProfileDto, UserProfile>()
                .ForMember(o => o.Cv, o => o.Ignore())
                .ForMember(o => o.ProfilePicture, o => o.Ignore());

            CreateMap<UploadedFile, UploadedFileDto>().ReverseMap();
            #endregion

            #region AppUser mappings
            CreateMap<AppUser, AppUserDto>().ReverseMap();
            #endregion AppUser;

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
            #endregion

            #region waitlist mapping
            CreateMap<Waitlist, WaitlistDto>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()));

            CreateMap<Waitlist, UpdateWaitlistDto>().ReverseMap();

            CreateMap<Waitlist, CreateWaitlistDto>().ReverseMap();
            #endregion

            #region notification mapping
            CreateMap<Notification, NotificationDto>()
                .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.Type.ToString()));
            CreateMap<Notification, UpdateNotificationDto>().ReverseMap();
            CreateMap<Notification, CreateNotificationDto>().ReverseMap();
            #endregion

            #region group mapping
            CreateMap<Group, GroupDto>().ReverseMap();
            CreateMap<Group, GroupDetailDto>().ReverseMap();
            CreateMap<Group, UpdateGroupDto>().ReverseMap();
            CreateMap<Group, CreateGroupDto>().ReverseMap();
            #endregion

            #region notification
            CreateMap<Notification, NotificationDto>().ReverseMap();
            CreateMap<Notification, UpdateNotificationDto>().ReverseMap();
            CreateMap<Notification, CreateNotificationDto>().ReverseMap();
            #endregion notification

            #region group mapping
            CreateMap<Group, GroupDto>();
            CreateMap<UpdateGroupDto, Group>();
            CreateMap<CreateGroupDto, Group>();
            #endregion group

            #region standing mapping
            CreateMap<Standing, StandingDto>().ReverseMap();
            CreateMap<Standing, UpdateStandingDto>().ReverseMap();
            CreateMap<Standing, CreateStandingDto>().ReverseMap();
            #endregion standing

            #region division mapping
            CreateMap<Division, DivisionDto>().ReverseMap();
            CreateMap<Division, UpdateDivisionDto>().ReverseMap();
            CreateMap<Division, CreateDivisionDto>().ReverseMap();
            #endregion division

            #region step mapping
            CreateMap<Step, StepDto>().ReverseMap();
            CreateMap<Step, UpdateStepDto>().ReverseMap();
            CreateMap<Step, CreateStepDto>().ReverseMap();
            #endregion

            #region subStep mapping
            CreateMap<SubStep, SubStepDto>().ReverseMap();
            CreateMap<SubStep, UpdateSubStepDto>().ReverseMap();
            CreateMap<SubStep, CreateSubStepDto>().ReverseMap();
            #endregion

            #region Resource mapping
            CreateMap<Resource, ResourceDto>();
            CreateMap<Resource, ResourceListDto>();
            CreateMap<Resource, CreateResourceDto>().ReverseMap();
            CreateMap<Resource, UpdateResourceDto>().ReverseMap();
            CreateMap<ResourceTopic, ResourceTopicsDto>();
            CreateMap<ResourceTopic, CreateTopicDto>().ReverseMap();
            CreateMap<ResourceTopic, UpdateResourceTopicDto>().ReverseMap();
            #endregion

            #region Announcement mapping
            CreateMap<Announcement, AnnouncementDto>().ReverseMap();
            CreateMap<Announcement, UpdateAnnouncementDto>().ReverseMap();
            CreateMap<Announcement, CreateAnnouncementDto>().ReverseMap();
            #endregion
        }
    }
}
