using Application.Contracts.Persistence;

using Domain;

using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;


namespace Persistence.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _dbContext;

        private IContestRepository _contestRepositry;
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
        private IAnnouncementRepository _blogRepository;

        public UnitOfWork(AppDbContext dbContext,IServiceProvider services)
        {
            _services = services;
            _dbContext = dbContext;
        }

        public IContestRepository ContestsRepo
        {
            get
            {
                return _contestRepositry ??= new ContestRepository(_dbContext);
            }
        }

        public IUserProfileRepository UserProfileRepository
        {
            get
            {
                return _userProfileRepository ??= new UserProfileRepository(_dbContext);
            }
        }

        public IApplicationRepository ApplicationRepo
        {
            get
            {
                return _applicationRepository ??= new ApplicationRepository(_dbContext);
            }
        }

        public IWaitlistRepository WaitlistRepo
        {
            get
            {
               return  _waitlistRepository ??= new WaitlistRepository(_dbContext);
            }
        }

        public INotificationRepository NotificationRepo
        {
            get
            {
                return _notificationRepository ??= new NotificationRepository(_dbContext);
            }
        }

        public IGroupRepository GroupRepo
        {
            get
            {
                return _groupRepository ??= new GroupRepository(_dbContext);

            }
        }

        public IQuestionRepository QuestionsRepo
        {
            get
            {
               return  _questionRepository ??= new QuestionRepository(_dbContext);
            }
        }

        public IStandingRepository StandingsRepo
        {
            get
            {
                return _standingRepository ??= new StandingRepository(_dbContext);
            }
        }

        public IDivisionRepository DivisionsRepo
        {
            get
            {
                return _divisionRepository ??= new DivisionRepository(_dbContext);
            }
        }

        public ISubmissionRepository SubmissionRepo
        {
            get
            {
                return _submissionRepository ??= new SubmissionRepository(_dbContext);
            }
        }

        public IStepRepository StepRepo
        {
            get
            {
                return _stepRepository ??= new StepRepository(_dbContext);
            }
        }

        public ISubStepRepository SubStepRepo
        {
            get
            {
                return _subStepRepository ??= new SubStepRepository(_dbContext);
            }
        }

        public IFileRepository FileRepository {
            get
            {
                return _fileRepository ??= new FileRepository(_dbContext);
            }
        }

        public IResourceRepository ResourceRepository
        {
            get
            {
                return _resourceRepository ??= new ResourceRepository(_dbContext);
            }
        }

        public IResourceTopicRepository ResourceTopicRepository
        {
            get
            {
                return _resourceTopicRepository ??= new ResourceTopicRepository(_dbContext);
             }
        }

        public UserManager<AppUser> UserManager
        {
            get
            {
                return _userManager ??= _services.GetService<UserManager<AppUser>>();
            }
        }

        public IAnnouncementRepository AnnouncementRepo
        {
            get
            {
                return _blogRepository ??= new AnnouncementRepository(_dbContext);
            }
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
