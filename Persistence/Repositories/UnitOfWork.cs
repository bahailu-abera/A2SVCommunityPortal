using Application.Contracts.Persistence;


namespace Persistence.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _dbContext;
        private IContestRepository _contestRepositry;
        private IWaitlistRepository _waitlistRepository;
        private INotificationRepository _notificationRepository;
        private IGroupRepository _groupRepository;

        private IApplicationRepository _applicationRepository;

        public UnitOfWork(AppDbContext dbContext)
        {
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

        public IApplicationRepository ApplicationRepo
        {
            get
            {
                if (_applicationRepository == null)
                    _applicationRepository = new ApplicationRepository(_dbContext);
                return _applicationRepository;
            }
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
