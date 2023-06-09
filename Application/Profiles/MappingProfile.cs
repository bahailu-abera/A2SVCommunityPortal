using Application.Features.ApplicationEntity.Dto;
using Application.Features.Contests.Dto;
using Application.Features.Groups.Dto;
using Application.Features.Notifications.Dto;
using Application.Features.Profile.DTOs;
using Application.Features.Questions.Dto;
using Application.Features.Standings.Dto;
using Application.Features.Submissions.Dto;
using Application.Features.Waitlist.Dto;
using Application.Features.Steps.Dto;
using Application.Features.SubSteps.Dto;
using AutoMapper;
using Domain;
using Application.Features.Divisions.Dto;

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

            #region UserProfile Mappings

            CreateMap<UserProfile, UserProfileDto>().ReverseMap();
            CreateMap<UserProfile, UpdateUserProfileDto>().ReverseMap();

            #endregion

            #region Application mapping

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

            #region waitlist mapping

            CreateMap<Waitlist, WaitlistDto>()
               .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
               .ReverseMap();

            CreateMap<Waitlist, UpdateWaitlistDto>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
                .ReverseMap();

            CreateMap<Waitlist, CreateWaitlistDto>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
                .ReverseMap();

            #endregion waitlist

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
            #region question mapping
            CreateMap<Question, QuestionDto>().ReverseMap();
            CreateMap<Question, UpdateQuestionDto>().ReverseMap();
            CreateMap<Question, CreateQuestionDto>().ReverseMap();
            #endregion question

            #region stainding mapping
            CreateMap<Standing, StandingDto>().ReverseMap();
            CreateMap<Standing, UpdateStandingDto>().ReverseMap();
            CreateMap<Standing, CreateStandingDto>().ReverseMap();

            #endregion stainding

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

            #endregion stainding

            #region step mapping
            CreateMap<Step, StepDto>().ReverseMap();
            CreateMap<Step, UpdateStepDto>().ReverseMap();
            CreateMap<Step, CreateStepDto>().ReverseMap();
            #endregion step

            #region subStep mapping
            CreateMap<SubStep, SubStepDto>().ReverseMap();
            CreateMap<SubStep, UpdateSubStepDto>().ReverseMap();
            CreateMap<SubStep, CreateSubStepDto>().ReverseMap();
            #endregion subStep
        }
    }
}
