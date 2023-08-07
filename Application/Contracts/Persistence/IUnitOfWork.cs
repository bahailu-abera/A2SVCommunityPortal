using Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Application.Contracts.Persistence
{
    public interface IUnitOfWork : IDisposable
    {
        IContestRepository ContestsRepository { get; }

        IUserProfileRepository UserProfileRepository { get; }

        IApplicationRepository ApplicationRepository { get; }

        IWaitlistRepository WaitlistRepository { get; }

        INotificationRepository NotificationRepository { get; }

        IGroupRepository GroupRepository { get; }

        IQuestionRepository QuestionsRepository { get; }

        IStandingRepository StandingsRepository { get; }

        ISubmissionRepository SubmissionRepository { get; }

        IDivisionRepository DivisionsRepository { get; }

        IStepRepository StepRepository { get; }

        ISubStepRepository SubStepRepository { get; }

        IResourceRepository ResourceRepository { get; }

        IResourceTopicRepository ResourceTopicRepository { get; }

        IFileRepository FileRepository { get; }

        UserManager<AppUser> UserManager { get; }

        IAnnouncementRepository AnnouncementRepository { get; }

        Task<int> SaveAsync();
    }
}
