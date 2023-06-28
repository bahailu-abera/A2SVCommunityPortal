using Domain;
using Microsoft.AspNetCore.Identity;

namespace Application.Contracts.Persistence
{
    public interface IUnitOfWork
    {
        IContestRepository ContestsRepo { get; }
        IUserProfileRepository UserProfileRepository { get; }
        IApplicationRepository ApplicationRepo { get; }
        IWaitlistRepository WaitlistRepo { get; }
        INotificationRepository NotificationRepo { get; }
        IGroupRepository GroupRepo { get; }
        IQuestionRepository QuestionsRepo { get; }
        IStandingRepository StandingsRepo { get; }
        ISubmissionRepository SubmissionRepo { get; }
        IDivisionRepository DivisionsRepo { get; }
        IStepRepository StepRepo { get; }
        ISubStepRepository SubStepRepo { get; }
        IResourceRepository ResourceRepository { get; }
        IResourceTopicRepository ResourceTopicRepository { get; }
        IFileRepository FileRepository { get; }
        UserManager<AppUser> UserManager { get; }
        IBlogRepository BlogRepo { get; }
        Task<int> SaveAsync();
        void Dispose();
    }
}
