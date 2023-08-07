using Application.Contracts.Persistence;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace Persistence.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _dbContext;

        private IContestRepository _contestRepository;
        private IUserProfileRepository _userProfileRepository;
        private IWaitlistRepository _waitlistRepository;
        private INotificationRepository _notificationRepository;
        private IGroupRepository _groupRepository;
        private ISubmissionRepository _submissionRepository;
        private IStepRepository _stepRepository;
        private ISubStepRepository _subStepRepository;

        private IApplicationRepository _applicationRepository;
        private IQuestionRepository _questionRepository;
        private IStandingRepository _standingRepository;
        private IDivisionRepository _divisionRepository;
        private IResourceRepository _resourceRepository;
        private IResourceTopicRepository _resourceTopicRepository;
        private IFileRepository _fileRepository;
        private UserManager<AppUser> _userManager;
        private readonly IServiceProvider _services;
        private IAnnouncementRepository _announcementRepository;

        public UnitOfWork(AppDbContext dbContext, IServiceProvider services)
        {
            _services = services;
            _dbContext = dbContext;
        }

        public IContestRepository ContestsRepository
        {
            get { return _contestRepository ??= new ContestRepository(_dbContext); }
        }

        public IUserProfileRepository UserProfileRepository
        {
            get { return _userProfileRepository ??= new UserProfileRepository(_dbContext); }
        }

        public IApplicationRepository ApplicationRepository
        {
            get { return _applicationRepository ??= new ApplicationRepository(_dbContext); }
        }

        public IWaitlistRepository WaitlistRepository
        {
            get { return _waitlistRepository ??= new WaitlistRepository(_dbContext); }
        }

        public INotificationRepository NotificationRepository
        {
            get { return _notificationRepository ??= new NotificationRepository(_dbContext); }
        }

        public IGroupRepository GroupRepository
        {
            get { return _groupRepository ??= new GroupRepository(_dbContext); }
        }

        public IQuestionRepository QuestionsRepository
        {
            get { return _questionRepository ??= new QuestionRepository(_dbContext); }
        }

        public IStandingRepository StandingsRepository
        {
            get { return _standingRepository ??= new StandingRepository(_dbContext); }
        }

        public IDivisionRepository DivisionsRepository
        {
            get { return _divisionRepository ??= new DivisionRepository(_dbContext); }
        }

        public ISubmissionRepository SubmissionRepository
        {
            get { return _submissionRepository ??= new SubmissionRepository(_dbContext); }
        }

        public IStepRepository StepRepository
        {
            get { return _stepRepository ??= new StepRepository(_dbContext); }
        }

        public ISubStepRepository SubStepRepository
        {
            get { return _subStepRepository ??= new SubStepRepository(_dbContext); }
        }

        public IFileRepository FileRepository
        {
            get { return _fileRepository ??= new FileRepository(_dbContext); }
        }

        public IResourceRepository ResourceRepository
        {
            get { return _resourceRepository ??= new ResourceRepository(_dbContext); }
        }

        public IResourceTopicRepository ResourceTopicRepository
        {
            get { return _resourceTopicRepository ??= new ResourceTopicRepository(_dbContext); }
        }

        public UserManager<AppUser> UserManager
        {
            get { return _userManager ??= _services.GetService<UserManager<AppUser>>(); }
        }

        public IAnnouncementRepository AnnouncementRepository
        {
            get { return _announcementRepository ??= new AnnouncementRepository(_dbContext); }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                _dbContext.Dispose();
            }
        }

        public async Task<int> SaveAsync()
        {
            return await _dbContext.SaveChangesAsync();
        }
    }
}
