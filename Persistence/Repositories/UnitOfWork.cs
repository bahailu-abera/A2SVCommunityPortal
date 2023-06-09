using Application.Contracts.Persistence;


namespace Persistence.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _dbContext;
        private IContestRepository _contestRepositry;
        private INotificationRepository _notificationRepository;
        private IGroupRepository _groupRepository;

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
