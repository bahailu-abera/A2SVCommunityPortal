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
        private IBlogRepository _blogRepository;

        public UnitOfWork(AppDbContext dbContext,IServiceProvider services)
        {
            _services = services;
            _dbContext = dbContext;
        }

        public IContestRepository ContestsRepo
        {
            get
            {
                if (_contestRepositry == null)
                    _contestRepositry = new ContestRepository(_dbContext);
                return _contestRepositry;
            }
        }

        public IUserProfileRepository UserProfileRepository
        {
            get { return _userProfileRepository ??= new UserProfileRepository(_dbContext); }
        }

        public IApplicationRepository ApplicationRepo
        {
            get { return _applicationRepository ??= new ApplicationRepository(_dbContext); }
        }
        public IWaitlistRepository WaitlistRepo
        {
            get
            {
                if (_waitlistRepository == null)
                    _waitlistRepository = new WaitlistRepository(_dbContext);
                return _waitlistRepository;
            }
        }
        public INotificationRepository NotificationRepo
        {
            get
            {
                if (_notificationRepository == null)
                    _notificationRepository = new NotificationRepository(_dbContext);

                return _notificationRepository;
            }
        }

        public IGroupRepository GroupRepo
        {
            get
            {
                if (_groupRepository == null)
                    _groupRepository = new GroupRepository(_dbContext);

                return _groupRepository;
            }
        }
        public IQuestionRepository QuestionsRepo
        {
            get
            {
                if (_questionRepository == null)
                    _questionRepository = new QuestionRepository(_dbContext);

                return _questionRepository;
            }
        }


        public IStandingRepository StandingsRepo
        {
            get
            {
                if (_standingRepository == null)
                    _standingRepository = new StandingRepository(_dbContext);

                return _standingRepository;
            }
        }

        public IDivisionRepository DivisionsRepo
        {
            get
            {
                if (_divisionRepository == null)
                    _divisionRepository = new DivisionRepository(_dbContext);

                return _divisionRepository;
            }
        }


        public ISubmissionRepository SubmissionRepo
        {
            get
            {
                if (_submissionRepository is null)
                    _submissionRepository = new SubmissionRepository(_dbContext);
                return _submissionRepository;
            }
        }
        public IStepRepository StepRepo
        {
            get
            {
                if (_stepRepository == null)
                    _stepRepository = new StepRepository(_dbContext);

                return _stepRepository;
            }
        }

        public ISubStepRepository SubStepRepo
        {
            get
            {
                if (_subStepRepository == null)
                    _subStepRepository = new SubStepRepository(_dbContext);

                return _subStepRepository;
            }
        }
    
        public IFileRepository FileRepository {
            get
            {
                if (_fileRepository == null)
                    _fileRepository = new FileRepository(_dbContext);
                return _fileRepository;
            }
        }

        public IResourceRepository ResourceRepository
        {
            get
            {
                if (_resourceRepository == null)
                    _resourceRepository = new ResourceRepository(_dbContext);

                return _resourceRepository;
            }
        }
        public IResourceTopicRepository ResourceTopicRepository
        {
            get
            {
                if (_resourceTopicRepository == null)
                    _resourceTopicRepository = new ResourceTopicRepository(_dbContext);

                return _resourceTopicRepository;
             }
            
        }

        public UserManager<AppUser> UserManager
        {
            get
            {
                if (_userManager == null)
                    _userManager = _services.GetService<UserManager<AppUser>>();
                return _userManager;

            }
        }


        public IBlogRepository BlogRepo
        {
            get
            {
                if (_blogRepository == null)
                    _blogRepository = new BlogRepository(_dbContext);

                return _blogRepository;
            }
        }
        public void Dispose()
        {
            _dbContext.Dispose();
            GC.SuppressFinalize(this);
        }

        public async Task<int> SaveAsync()
        {
            return await _dbContext.SaveChangesAsync();
        }
    }
}
