using Application.Common;
using Application.Features.ApplicationEntity.Dto;
using Application.Features.Blogs.Dto;
using Application.Features.Contests.Dto;
using Application.Features.Divisions.Dto;
using Application.Features.Group.Dto;
using Application.Features.Notifications.Dto;
using Application.Features.Profile.DTOs;
using Application.Features.Questions.Dto;
using Application.Features.Resource.DTOs;
using Application.Features.Standings.Dto;
using Application.Features.Steps.Dto;
using Application.Features.Submissions.Dto;
using Application.Features.SubSteps.Dto;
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
            CreateMap<Contest, ContestDetailDto>();

            #endregion

            #region UserProfile Mappings

            CreateMap<UserProfile, UserProfileDto>()
                .ForMember(o => o.Cv, o => o.MapFrom(o => o.Cv != null ? o.Cv.Url : null))
                .ForMember(o => o.ProfilePicture,
                    o => o.MapFrom(o => o.ProfilePicture != null ? o.ProfilePicture.Url : null));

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
                .ReverseMap();

            CreateMap<Waitlist, UpdateWaitlistDto>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
                .ReverseMap();

            CreateMap<Waitlist, CreateWaitlistDto>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
                .ReverseMap();

            #endregion

            #region notification mapping

            CreateMap<Notification, NotificationDto>()
                .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.Type.ToString()));
            CreateMap<Notification, UpdateNotificationDto>()
                .ReverseMap();
            CreateMap<Notification, CreateNotificationDto>()
                .ReverseMap();

            #endregion

            #region group mapping

            CreateMap<Group, GroupDto>()
                .ReverseMap();
            CreateMap<Group, GroupDetailDto>().ReverseMap();
            CreateMap<Group, UpdateGroupDto>()
                .ReverseMap();
            CreateMap<Group, CreateGroupDto>()
                .ReverseMap();

            #endregion

            #region notification

            CreateMap<Notification, NotificationDto>().ReverseMap();
            CreateMap<Notification, UpdateNotificationDto>().ReverseMap();
            CreateMap<Notification, CreateNotificationDto>().ReverseMap();
            // CreateMap<Task<IEnumerable<Notification>>, List<NotificationDto>>().ReverseMap();

            #endregion notification

            #region group mapping

            CreateMap<Group, GroupDto>();
            CreateMap<UpdateGroupDto, Group>();
            CreateMap<CreateGroupDto, Group>();

            #endregion group

            #region question mapping

            CreateMap<Question, QuestionDto>().ReverseMap();
            CreateMap<Question, UpdateQuestionDto>().ReverseMap();
            CreateMap<Question, CreateQuestionDto>().ReverseMap();

            #endregion question

            #region stainding mapping

            #region stainding mapping

            CreateMap<Standing, StandingDto>().ReverseMap();
            CreateMap<Standing, UpdateStandingDto>().ReverseMap();
            CreateMap<Standing, CreateStandingDto>().ReverseMap();

            #endregion stainding

            #endregion stainding mapping

            #region submission mapping

            CreateMap<Submission, SubmissionDto>().ReverseMap();
            CreateMap<Submission, UpdateSubmissionDto>().ReverseMap();
            CreateMap<Submission, CreateSubmissionDto>().ReverseMap();

            #endregion submission

            #region division mapping

            CreateMap<Division, DivisionDto>().ReverseMap();
            CreateMap<Division, UpdateDivisionDto>().ReverseMap();
            CreateMap<Division, CreateDivisionDto>().ReverseMap();

            #endregion division

            #region step mapping

            CreateMap<Step, StepDto>()
                .ReverseMap();
            CreateMap<Step, UpdateStepDto>()
                .ReverseMap();
            CreateMap<Step, CreateStepDto>()
                .ReverseMap();

            #endregion

            #region subStep mapping

            CreateMap<SubStep, SubStepDto>()
                .ReverseMap();
            CreateMap<SubStep, UpdateSubStepDto>()
                .ReverseMap();
            CreateMap<SubStep, CreateSubStepDto>()
                .ReverseMap();

            #endregion

            #region Resource mapping
            CreateMap<Resource, ResourceDto>();
            CreateMap<Resource, ResourceListDto>();
            CreateMap<Resource, CreateResourceDto>()
                .ReverseMap();
            CreateMap<Resource, UpdateResourceDto>()
                .ReverseMap();
            CreateMap<ResourceTopic, ResourceTopicsDto>();
            CreateMap<ResourceTopic, CreateTopicDto>()
                .ReverseMap();
            CreateMap<ResourceTopic, UpdateResourceTopicDto>()
                .ReverseMap(); 
            #endregion

 
            #region Blog mapping 

            CreateMap<Blog, BlogDto>().ReverseMap();
            CreateMap<Blog, UpdateBlogDto>().ReverseMap();
            CreateMap<Blog, CreateBlogDto>().ReverseMap();

            #endregion blog
        }
    }
}
